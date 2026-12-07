"""Live Profile 3 verification tests for SlayTheRelicsExporter."""

from __future__ import annotations

import os
import time
import unittest
import urllib.request
from typing import Any

from mcp_client import McpVerifyClient


class SlayTheRelicsVerifyTests(unittest.TestCase):
    client: McpVerifyClient
    _original_relic_stats: bool | None = None
    _toggled_relic_stats: bool = False

    @classmethod
    def setUpClass(cls) -> None:
        if cls.client is None:
            raise RuntimeError("McpVerifyClient must be injected by run_suite.py")
        cls.client.ensure_game_running()

    @classmethod
    def tearDownClass(cls) -> None:
        try:
            if cls._toggled_relic_stats and cls._original_relic_stats is False:
                cls._set_relic_stats_enabled(False)
            cls.client.ensure_main_menu()
        except Exception:
            pass

    @classmethod
    def _open_exporter_settings_checkbox(cls) -> tuple[dict[str, Any], bool]:
        cls.client.ensure_main_menu()
        cls.client.call_tool("dev_jump", {"target_type": "submenu", "target_id": "NModdingScreen"})
        time.sleep(0.3)

        rows = cls.client.find_nodes(type_filter="NModMenuRow")
        exporter_row = next(
            (
                row
                for row in rows
                if any(
                    "SlayTheRelicsExporter" in (node.get("text") or "")
                    for node in cls.client.find_nodes(name_filter="Title", root_path=row["path"])
                )
            ),
            None,
        )
        if exporter_row is None:
            raise AssertionError("SlayTheRelicsExporter row not found in NModdingScreen")

        cls.client.call_tool("dev_ui_interact", {"action": "click", "node_path": exporter_row["path"]})
        panel = cls.client.find_node(name_filter="StreSettingsPanel")
        if panel is None:
            raise AssertionError("StreSettingsPanel did not appear after clicking SlayTheRelicsExporter row")

        checkboxes = cls.client.find_nodes(type_filter="CheckBox", root_path=panel["path"])
        relic_cb = next(
            (cb for cb in checkboxes if "Relic Stats" in (cb.get("text") or "")),
            None,
        )
        if relic_cb is None:
            raise AssertionError("'Enable Built-in Relic Stats' CheckBox not found in StreSettingsPanel")

        props = cls.client.call_tool(
            "dev_read_node_property",
            {"node_path": relic_cb["path"], "member_names": ["ButtonPressed"]},
        )
        pressed = bool(props.get("values", {}).get("ButtonPressed"))
        return relic_cb, pressed

    @classmethod
    def _set_relic_stats_enabled(cls, desired: bool) -> bool:
        relic_cb, current = cls._open_exporter_settings_checkbox()
        if current != desired:
            cls.client.call_tool("dev_ui_interact", {"action": "click", "node_path": relic_cb["path"]})
            _, updated = cls._open_exporter_settings_checkbox()
            if updated != desired:
                raise AssertionError(f"Failed to toggle Built-in Relic Stats CheckBox to {desired}")
        return current

    def _get_relic_tip_texts(self, relic_id: str) -> list[str]:
        rp = self.client.call_tool("get_relics_and_potions")
        relics = rp.get("relics", [])
        target = next(
            (
                r
                for r in relics
                if (r.get("id") or "").upper() == relic_id.upper()
                or (r.get("entry") or "").upper() == relic_id.upper()
            ),
            None,
        )
        self.assertIsNotNone(target, f"Relic '{relic_id}' missing from get_relics_and_potions: {relics}")
        texts: list[str] = []
        for tip in target.get("hover_tips", []) or []:
            title = tip.get("title") or ""
            desc = tip.get("description") or ""
            texts.append(f"{title}\n{desc}".strip())
        return texts

    def _assert_relic_tip_contains(self, relic_id: str, expected_substring: str) -> None:
        tips = self._get_relic_tip_texts(relic_id)
        combined = "\n---\n".join(tips)
        self.assertIn(
            expected_substring,
            combined,
            f"Expected '{expected_substring}' in hover_tips for {relic_id}, got:\n{combined}",
        )

    def _setup_combat(
        self,
        *,
        encounter: str,
        relics: list[str],
        mode: str = "standard",
        seed: str = "STRVERIFY01",
    ) -> dict[str, Any]:
        return self.client.call_tool(
            "dev_setup_scenario",
            {
                "character": "IRONCLAD",
                "mode": mode,
                "ascension": 0,
                "seed": seed,
                "fast_mode": "instant",
                "unlock_all": True,
                "relics": relics,
                "encounter_or_event": encounter,
            },
        )

    def _find_first_enemy_id(self) -> int:
        state = self.client.call_tool("get_game_state")
        enemies = state.get("combat", {}).get("enemies", [])
        alive = [e for e in enemies if (e.get("hp", 0) or 0) > 0]
        self.assertTrue(alive, f"Expected at least one alive enemy in combat, got: {enemies}")
        return int(alive[0]["combat_id"])

    def _play_strike_against(self, target_combat_id: int) -> None:
        state = self.client.call_tool("get_game_state")
        hand = state.get("combat", {}).get("hand", [])
        strike = next(
            (card for card in hand if "STRIKE" in (card.get("id") or "").upper() and card.get("can_play")),
            None,
        )
        self.assertIsNotNone(strike, f"No playable STRIKE found in hand: {hand}")
        self.client.call_tool(
            "play_card",
            {
                "hand_index": strike["index"],
                "target_combat_id": target_combat_id,
                "include_state": False,
                "wait_for_idle": True,
            },
        )

    def test_01_mod_loaded_patches_and_clean_logs(self) -> None:
        cursor = self.client.get_log_cursor()
        mods_info = self.client.call_tool("dev_inspect_mods")
        exporter = next((m for m in mods_info.get("mods", []) if m.get("id") == "SlayTheRelicsExporter"), None)
        self.assertIsNotNone(exporter, "SlayTheRelicsExporter must be loaded")
        self.assertEqual(exporter.get("state"), "Loaded")

        patches = self.client.call_tool(
            "dev_inspect_harmony_patches",
            {"owner_filter": "com.spireblight.slaytherelicsexporter"},
        )
        self.assertGreater(patches.get("count", 0), 0, "Expected SlayTheRelicsExporter Harmony patches")

        errors = self.client.call_tool(
            "dev_read_logs",
            {"level_filter": "ERROR", "regex": "SlayTheRelicsExporter", "max_lines": 50},
        )
        self.assertEqual(errors.get("lines", []), [], f"Unexpected SlayTheRelicsExporter errors: {errors}")
        self.client.assert_invariants_clean(cursor)

    def test_02_settings_panel_and_ensure_relic_stats_enabled(self) -> None:
        cursor = self.client.get_log_cursor()
        relic_cb, initial_pressed = self._open_exporter_settings_checkbox()
        self.__class__._original_relic_stats = initial_pressed
        if not initial_pressed:
            self._set_relic_stats_enabled(True)
            self.__class__._toggled_relic_stats = True
        self.assertIsNotNone(relic_cb)
        self.client.ensure_main_menu()
        self.client.assert_invariants_clean(cursor)

    def test_03_relic_stats_shuriken(self) -> None:
        cursor = self.client.get_log_cursor()
        self._setup_combat(encounter="CEREMONIAL_BEAST_BOSS", relics=["SHURIKEN"], seed="STRSHUR01")
        enemy_id = self._find_first_enemy_id()
        self.client.call_tool("dev_modify_player", {"energy": 5})
        self.client.call_tool(
            "dev_modify_cards",
            {"action": "add", "card_id": "STRIKE_IRONCLAD", "pile": "hand", "count": 3},
        )
        for _ in range(3):
            self._play_strike_against(enemy_id)

        self._assert_relic_tip_contains("SHURIKEN", "Strength gained:")
        self.client.assert_invariants_clean(cursor)

    def test_04_relic_stats_pen_nib(self) -> None:
        cursor = self.client.get_log_cursor()
        self._setup_combat(encounter="CEREMONIAL_BEAST_BOSS", relics=["PEN_NIB"], seed="STRPENNIB01")
        enemy_id = self._find_first_enemy_id()
        self.client.call_tool("dev_modify_player", {"energy": 12})

        # Add and play 5 attacks at a time to stay inside the 10-card hand cap.
        for _batch in range(2):
            self.client.call_tool(
                "dev_modify_cards",
                {"action": "add", "card_id": "STRIKE_IRONCLAD", "pile": "hand", "count": 5},
            )
            for _ in range(5):
                self._play_strike_against(enemy_id)

        self._assert_relic_tip_contains("PEN_NIB", "Attacks doubled:")
        self.client.assert_invariants_clean(cursor)

    def test_05_relic_stats_tungsten_rod(self) -> None:
        cursor = self.client.get_log_cursor()
        self._setup_combat(encounter="FUZZY_WURM_CRAWLER_WEAK", relics=["TUNGSTEN_ROD"], seed="STRTUNG01")
        self.client.call_tool("dev_modify_player", {"hp": 80, "max_hp": 80})

        triggered = False
        for _ in range(4):
            self.client.call_tool("end_turn", {"wait_for_idle": True})
            tips = "\n".join(self._get_relic_tip_texts("TUNGSTEN_ROD"))
            if "Damage prevented:" in tips:
                triggered = True
                break
        self.assertTrue(triggered, "Expected TUNGSTEN_ROD 'Damage prevented:' tip after enemy attack turn")
        self.client.assert_invariants_clean(cursor)

    def test_06_relic_stats_white_beast_statue(self) -> None:
        cursor = self.client.get_log_cursor()
        self._setup_combat(encounter="FUZZY_WURM_CRAWLER_WEAK", relics=["WHITE_BEAST_STATUE"], seed="STRBEAST01")
        self.client.call_tool("dev_combat_control", {"action": "win_combat", "wait_for_idle": True, "timeout_ms": 15000})
        self._assert_relic_tip_contains("WHITE_BEAST_STATUE", "Expected extra potions:")
        self.client.assert_invariants_clean(cursor)

    def test_07_dread_mode_boss_buffs_and_hitboxes(self) -> None:
        cursor = self.client.get_log_cursor()
        self._setup_combat(
            encounter="CEREMONIAL_BEAST_BOSS",
            relics=["BURNING_BLOOD"],
            mode="dread",
            seed="STRDREAD01",
        )
        state = self.client.call_tool("get_game_state")
        self.assertEqual((state.get("game_mode") or "").lower(), "dread", f"Expected Dread game_mode, got: {state}")
        enemies = state.get("combat", {}).get("enemies", [])
        self.assertTrue(
            any("CEREMONIAL_BEAST" in (e.get("monster_id") or "").upper() for e in enemies),
            f"Expected CEREMONIAL_BEAST enemy in Dread boss combat, got: {enemies}",
        )

        creatures = [c for c in self.client.find_nodes(type_filter="NCreature") if c.get("type") == "NCreature"]
        self.assertGreaterEqual(len(creatures), 2, f"Expected player and boss NCreature nodes, got: {creatures}")
        for creature in creatures:
            hitbox = self.client.find_node(name_filter="Hitbox", root_path=creature["path"])
            rect = (hitbox or creature).get("global_rect") or {}
            self.assertGreater(rect.get("width", 0), 0, f"Zero-width NCreature hitbox: {hitbox or creature}")
            self.assertGreater(rect.get("height", 0), 0, f"Zero-height NCreature hitbox: {hitbox or creature}")

        boss_icon = self.client.find_node(type_filter="NTopBarBossIcon")
        self.assertIsNotNone(boss_icon, "Expected NTopBarBossIcon in top bar during Dread boss combat")
        boss_rect = boss_icon.get("global_rect") or {}
        self.assertGreater(boss_rect.get("width", 0), 0, f"Zero-width boss icon hitbox: {boss_icon}")
        self.assertGreater(boss_rect.get("height", 0), 0, f"Zero-height boss icon hitbox: {boss_icon}")

        boss_props = self.client.call_tool(
            "dev_read_node_property",
            {"node_path": boss_icon["path"], "member_names": ["_hoverTips"]},
        )
        self.assertTrue(
            boss_props.get("values", {}).get("_hoverTips"),
            f"Expected non-empty NTopBarBossIcon._hoverTips, got: {boss_props}",
        )
        self.client.assert_invariants_clean(cursor)

    def test_08_optional_local_backend_health(self) -> None:
        backend_url = os.environ.get("STR_BACKEND_URL", "").strip()
        if not backend_url:
            self.skipTest("STR_BACKEND_URL is not set; skipping local backend probe.")
        with urllib.request.urlopen(backend_url.rstrip("/") + "/health", timeout=5.0) as resp:
            self.assertEqual(resp.status, 200)

#!/usr/bin/env python3
"""Runner for SlayTheRelicsExporter automated MCP verification suites."""

from __future__ import annotations

import argparse
import sys
import unittest
from pathlib import Path

SUITE_DIR = Path(__file__).resolve().parent
if str(SUITE_DIR) not in sys.path:
    sys.path.insert(0, str(SUITE_DIR))

from mcp_client import McpVerifyClient  # noqa: E402
from test_mcp_client_unit import McpClientUnitTests  # noqa: E402
from test_slay_the_relics import SlayTheRelicsVerifyTests  # noqa: E402


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="Run SlayTheRelicsExporter MCP verification suites.")
    parser.add_argument("--offline", action="store_true", help="Run only offline unit tests (no STS2 needed).")
    parser.add_argument("--url", default=None, help="Optional Streamable HTTP MCP URL (overrides STS2_MCP_URL).")
    parser.add_argument("--keep-running", action="store_true", help="Keep STS2 running if this suite launched it.")
    parser.add_argument("-k", dest="pattern", default=None, help="Filter unittest test method names.")
    parser.add_argument("-v", "--verbose", action="store_true", help="Verbose unittest output.")
    args = parser.parse_args(argv)

    loader = unittest.TestLoader()
    if args.pattern:
        loader.testNamePatterns = [f"*{args.pattern}*"]
    verbosity = 2 if args.verbose else 1

    if args.offline:
        suite = loader.loadTestsFromTestCase(McpClientUnitTests)
        res = unittest.TextTestRunner(verbosity=verbosity).run(suite)
        return 0 if res.wasSuccessful() else 1

    with McpVerifyClient(url=args.url) as client:
        try:
            SlayTheRelicsVerifyTests.client = client
            suite = loader.loadTestsFromTestCase(SlayTheRelicsVerifyTests)
            res = unittest.TextTestRunner(verbosity=verbosity).run(suite)
            return 0 if res.wasSuccessful() else 1
        finally:
            if not args.keep_running:
                client.shutdown_if_owned()


if __name__ == "__main__":
    raise SystemExit(main())

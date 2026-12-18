## Detected Hints

### hint: test-framework-upgrade
- **Status**: active
- **Priority**: SHOULD
- **Evidence**: Deprecated xunit v2; keep runner and framework changes together. No project moves, only two levels of dependencies and one test consumer.
- **Detected**: 02-upgrade-ordermanager

## Breakdown Decisions

### task: 02-upgrade-ordermanager
- Research test packages, then implement and validate together. No three-project chain, large replacement batch or stubs.

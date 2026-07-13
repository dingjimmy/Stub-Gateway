# Run the stub service — TDD implementation plan

## Goal
Implement the **Run the stub service** capability by taking each currently skipped acceptance test in `RunStubServiceTests.cs` and delivering it **one at a time** using strict **Red → Green → Refactor**.

## Test sequence (one-by-one)
1. `Start listening on a chosen port`
2. `Service reports readiness for test traffic`
3. `Stop releases the port`
4. `Second instance on same port is rejected`

## Per-test loop (repeat for each test above)
1. **Red**
   - Unskip only the current target test.
   - Run a filtered test command for that single example.
   - Confirm failure is for the expected missing behavior.
2. **Green**
   - Implement the minimum production code (and container-facing test assertions) to satisfy that one test.
   - Re-run the same filtered test until it passes.
3. **Refactor**
   - Clean up duplication/naming while preserving behavior.
   - Re-run the same filtered test to ensure it stays green.
4. **Stability check**
   - Run all tests in `RunStubServiceTests` to confirm no regression among implemented examples.
5. **Stop and commit message**
   - Stop immediately after the current test is passing.
   - Show a proposed Conventional Commit message for your approval before committing.

## Implementation notes for this capability
- Use container-based acceptance testing only: tests must exercise the deployable container image from outside the process boundary.
- Reuse the existing container fixture/runtime approach already used by distribution tests.
- Add a status endpoint/contract that reports readiness and base URL.
- Ensure shutdown releases listener resources.
- Ensure startup on an already-bound port fails with a clear, testable error and does not impact the first running instance.

## Execution rules
- Never work on the next test until the current test is green and reviewed.
- Keep commits scoped to one test’s behavior plus necessary harness/refactor.
- Use filtered test runs during red/green; use broader runs only for safety after each green.

# Bugs

Severity: `Blocker`, `Major`, `Minor`. When a bug is fixed, move it to "Fixed" with the confirmed cause.

## Open

### B-01 Scene Fusion throws errors as soon as a session starts
**Severity:** Blocker for live collaboration. Other work can continue.

**Setup:** Scene Fusion 2.0.5 on Unity 6000.7.1f1, on David's MacBook Pro M1

**Steps:** Open the project and start a Scene Fusion session. It fails before anyone else joins.

**Result:**
- The Console repeats `Exception: Cannot write over unreleased segment (Offset: 0, Count: 7)`, from `KS.SF.Reactor.ksStreamBuffer` by way of `sfService.Update`.
- Synced Game Objects stays at zero.
- David's session showed one user while his partner's showed two.
- The Scene view was very hard to navigate, some objects had extremely large coordinates, and the scene looked empty.

**Confirmed:**
- After restarting Unity without a session, the objects are visible and there are no errors or warnings.
- In David's logs, the first error is `SocketException: The socket is not connected`, when Scene Fusion sends data over UDP. "Unreleased segment" follows from it and then repeats, so nothing syncs.
- Scene Fusion's [install page](https://www.kinematicsoup.com/scene-fusion/install/) lists Unity 2022.3 and 6.0 to 6.5, not 6.7.
- On 6.7, Scene Fusion also fills the Console with "Unable to find field s_Current". That affects its idle detection only.

**Possible causes, not proven:** UDP blocked by David's network, VPN or firewall, or a problem specific to Unity 6.7. The extreme coordinates are unexplained.

**Next check:** T-02 in TASKS.md, on Unity 6000.3.31f1 and the usual network. If the socket error returns, repeat it once on a phone hotspot.

**Until then:** don't start Scene Fusion sessions in the 6.7 project. Failing sessions write hundreds of MB of logs.

## Fixed
None yet.

## Template
```
### B-00 Short description
Severity, setup (Unity version, device), steps, expected result, actual result, confirmed facts, guesses, next check
```

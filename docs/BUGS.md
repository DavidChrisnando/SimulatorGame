# Bugs

Severity: `Blocker`, `Major`, `Minor`. When a bug is fixed, move it to "Fixed" with the confirmed cause.

## Open

### B-01 Scene Fusion throws errors as soon as a session starts
**Severity:** Major. The workaround below is needed on both laptops.

**Setup:** Scene Fusion 2.0.5 on David's MacBook Pro M1, on both Unity 6000.7.1f1 and 6000.3.31f1

**Steps:** Open the project and start a Scene Fusion session. It fails before anyone else joins.

**Result:**
- First error: `SocketException: The socket is not connected`, from `UdpClient.BeginSend` in `ksBaseRoom.PostUpdate`.
- Then `write offset: 2, count: 0`, and often `Cannot write over unreleased segment` without end, or `Disconnected: RESET`.
- Nothing syncs. On 6.7, the two laptops also showed different user counts and the Scene view was hard to navigate.

**Confirmed:**
- The Unity version is not the cause: 3 connections in 2 sessions failed the same way on 6000.3.31f1.
- Scene Fusion uses TCP and UDP. TCP to the session server (139.99.122.108:21312) opened, but UDP to the same port was refused, also from a plain Python script. WARP and VPNs were off.
- The plugin doesn't recover from the failed UDP send. The "unreleased segment" errors follow from that.
- With `EnableUDPClientFrames` turned off in memory, so that everything uses TCP, a solo session on 6000.3.31f1 ran about 2 minutes with 0 errors and 3 synced objects.

**Not proven:** who refuses UDP. The timing suggests the server's end, but only one server and one network were checked. The extremely large object coordinates seen on 6.7 are unexplained.

**Workaround:** `Assets/Editor/SceneFusionWorkaround/SceneFusionUdpWorkaround.cs`, on branch `scene-fusion-setup`, turns `EnableUDPClientFrames` off for each connection. On David's Mac it worked after an Editor restart, with 3 objects synced and 0 errors. Both laptops need it.

**Limits seen:** a cube created while Scene Fusion was reconnecting was lost, and an empty session closes within about 20 seconds.

**Two people:** tested on 22 December 2026. David reports that it works. On his Mac, the main session ran about 17 minutes without errors, and neither the socket error nor "unreleased segment" appeared. Before that, rejoining a session he had just left timed out once, cause unknown, and a new session worked. The partner's logs haven't been checked.

**Still open:** a report to KinematicSoup is drafted for David to review. Remove the workaround once they fix the cause.

**Don't start sessions without the workaround.** Failing sessions write hundreds of MB of logs.

## Fixed
None yet.

## Template
```
### B-00 Short description
Severity, setup (Unity version, device), steps, expected result, actual result, confirmed facts, guesses, next check
```

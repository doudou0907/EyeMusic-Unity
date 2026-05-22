Drum Prejudge Ring Setup

Purpose:
- Attach to a rectangular or square plane/quad.
- Press Space to start prejudge.
- A circular ring shrinks from outside to center.
- Press J to trigger the hit flash.

Files:
- DrumPrejudgeRing.shader
- DrumPrejudgeRingController.cs
- DrumPrejudgeRingInputTest.cs

How to use:
1) Put a Plane or Quad in the scene.
2) Add DrumPrejudgeRingController.
3) Add DrumPrejudgeRingInputTest.
4) Press Play.
5) Press Space to start the ring shrink.
6) Press J to hit.

Notes:
- The script creates and assigns a runtime material automatically.
- The plane should face the camera so the ring is visible.
- preWindow controls how long the shrink lasts.
- goodWindow controls whether J counts as a hit or miss.

# Fixed-Camera-Systems
Gameplay components for a game with fixed cameras, like the original Resident Evil (1996).

- Make sure project is using Cinemachine.
- Assign 'CamSwitch' component to each Cinemachine Camera.
- Add Colliders, set to trigger, as children of the Camera.
- Position the colliders in entrances to the space which that camera should be enabled, like a doorway.
- Add a gameobject with the 'FixedCameraManager'

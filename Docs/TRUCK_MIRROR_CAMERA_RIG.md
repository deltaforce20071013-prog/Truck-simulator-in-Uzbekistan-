# Truck mirror camera rig

The `TruckMirrorCameraRig` component supports independent live camera feeds for truck mirrors.

## Suggested mirror channels

Assign the arrays in the same order:

1. Rear-view mirror
2. Left side mirror
3. Right-down blind-spot mirror
4. Front-down mirror

Every channel needs:
- A dedicated Unity Camera.
- A mount Transform positioned and rotated where that mirror camera should sit.
- A RenderTexture with a mobile-appropriate resolution.
- A UI RawImage that displays the RenderTexture.

The rig copies each mount's world position and rotation during `LateUpdate`, so the mirror view follows truck movement and steering. Set the camera field of view and clipping planes per channel in the Inspector. Flip individual displays using the matching entry in `flipHorizontally`.

## Mobile performance notes

Start with modest RenderTexture sizes (for example 256x256 or 512x256), disable shadows on mirror cameras, and use appropriate culling masks. Four extra cameras can be expensive on mobile GPUs; profile on the target phone and reduce update frequency or resolution if frame rate drops.

This is a source component only. The Unity scene still needs the cameras, anchors, textures, RawImages, and array references assigned in the Inspector.
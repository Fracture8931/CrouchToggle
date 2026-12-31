# Changelog

## 1.2.0
- Added an optional **grab toggle**: press the grab toggle key once to keep holding an object without holding the mouse button, press again to release.
  - Config section `GrabToggle`: `Enabled` (default **true**), `Key` (default **MiddleButton**; mouse buttons and several keyboard keys available), and `Mode` (**Toggle** or **Hold**, same choice as the crouch extra key).
  - While chat is open, the grab toggle key does not flip the toggle.
  - The default MiddleButton avoids clashing with the vanilla Rotate action (right mouse button). Assigning the grab toggle to the right mouse button makes it share the button with Rotate.

## 1.1.1
- Declared the BepInExPack dependency in the package manifest.

## 1.1.0
- Published on Thunderstore (team Fracture), with the AI Generated category.

## 1.0.0
- Initial release: extra crouch key (default C) with its own Toggle/Hold mode, working alongside the game's own crouch setting.

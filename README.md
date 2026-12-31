# CrouchToggle
R.E.P.O. client mod: gives crouch BOTH a hold key and a toggle key at the same time, and can optionally toggle grabbing.

The game itself lets each action be hold OR toggle per control scheme.
This mod adds one extra crouch key with its own mode, OR-ed into the game's
crouch state, so the two modes coexist:

- Vanilla Crouch key (left Ctrl): keeps the game's own hold/toggle setting.
- Extra key (default C, freely rebindable): Toggle or Hold, your choice.

Combinations that work:
- Game = Hold (Ctrl hold) + extra = Toggle (C toggles)  [default]
- Game = Toggle (Ctrl toggles) + extra = Hold (C holds)

While chat is open, the extra key does not flip the toggle.

## Grab toggle (new in 1.2.0, ON by default)
Press the grab toggle key once to keep holding an object without holding the
mouse button; press it again to release.

- Config section `GrabToggle`: `Enabled` (default true), `Key` (default
  MiddleButton; mouse buttons and several keyboard keys available), and
  `Mode` (Toggle or Hold, like the crouch extra key).
- While chat is open, the grab toggle key does not flip the toggle.
- The default MiddleButton is chosen so it does not clash with the vanilla
  Rotate action (right mouse button). If you assign the grab toggle to the
  right mouse button, it will share the button with Rotate.
- The cart uses the same grab input as regular objects, so the grab toggle
  works on the cart too.
- Vehicle grab is not covered: it uses a separate input, and the game
  already makes it toggle by default (since v0.5.0).

Config: BepInEx/config/muse.crouchtoggle.cfg (also shown in REPOConfig)
- General/Enabled: on/off
- Keys/ToggleKey: the extra crouch key, any key
- Keys/Mode: Toggle or Hold
- GrabToggle/Enabled: grab toggle on/off (default on)
- GrabToggle/Key: the grab toggle key
- GrabToggle/Mode: Toggle or Hold (default Toggle)

Client-side only. The game's own keybind list and defaults are not modified.

## Changelog
See CHANGELOG.md.

## Bug reports & feature requests
Open an [Issue](https://github.com/Fracture8931/CrouchToggle/issues) in this repository. Thunderstore has no comment section, so reports posted there cannot be read.

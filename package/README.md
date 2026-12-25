# ShipPins

**Pins every ship and cart on the map, modded ones included.**

- Ships, carts, wagons and siege machines get a pin with their build icon and in-game name.
- The pins move with them. The ship you steer has no pin because your own marker is there.
- Works on its own. With ValheimPlus it replaces V+'s own boat and cart pins, so each ship has one pin.
- Client-side only. Nothing is saved to your map, so it is safe to add or remove.

## Map options

**ShipPins Options** on the large map opens the switches for vanilla ships, modded ships, vanilla carts, modded carts and siege carts. Names that overlap are hidden until you zoom in.

## Settings

The file is `BepInEx/config/onononoki.ShipPins.cfg`.

| Setting | Default | Effect |
|---|---|---|
| Enabled | true | Shows the pins. |
| UpdateSeconds | 2 | Seconds between position updates, 0.5 to 10. |
| IconSize | 1.5 | Pin size, 1 to 2. |
| ShowMapToggles | true | Shows ShipPins Options on the map. |
| HideOverlappingLabels | true | Hides names that overlap. |
| ShowVanillaShips, ShowModdedShips, ShowVanillaCarts, ShowModdedCarts, ShowSiegeCarts | true | The same switches as on the map. |

## Good to know

- A ship that moves far away from you keeps its last known position until your game hears about it.
- Checked with ValheimPlus, OdinShip, LoxWagon and Crafty Carts Remake.

## Thanks

- [aasmall](https://github.com/aasmall) for the client-side mode and two pin fixes.

## Feedback

Bugs and ideas are welcome on [GitHub](https://github.com/Ononononoki/ShipPins/issues). The source code is there too.

Made with the help of AI tools.

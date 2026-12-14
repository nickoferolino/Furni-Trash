FurniTrash UI | 640 x 360
Copy FurniTrashUI directly into Assets. After compilation run Tools > FurniTrash > Configure UI Sprites. It updates every PNG in Assets/FurniTrashUI/Sprites only. Keep your existing canvas settings.
Manual alternative: Sprite (2D and UI), Single, 100 PPU, Point, no compression or mipmaps. Sprite Editor borders on all sides are 4 for Panel and 3 for Inset, Slot variants, Track and button backgrounds. Other sprites have zero borders.

Use Image Type Sliced with Fill Center for bordered sprites. Use Simple for headers, icons and dividers. Tint is a white tile for custom colors. Fill can use Filled > Horizontal. Set Image color to white to preserve the palette.
Button transition = Sprite Swap. Use Normal as source, Hover for Highlighted and Selected, Pressed and Disabled for their respective states. Add icons as centered 9 x 9 child Images with Raycast Target off. Keep TMP labels and recipe art separate.

Suggested reference sizes in canvas units
Panel 224 x 224 centered. Header 222 x 22 inset 1 from top. Close 16 x 16.
Inset 204 x 80. Slot 36 x 36. Square buttons 18 x 18.
Allow 58 high for requirements. Action 136 x 20.
Use HeaderPress and HeaderShredder interchangeably. Use #49382F for text and #FFF9E8 on Action.
At fractional screen scales, one-pixel edges may vary slightly. Check at 1280 x 720 or 1920 x 1080.

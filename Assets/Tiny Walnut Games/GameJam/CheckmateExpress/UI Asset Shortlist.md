# Checkmate Express UI Asset Shortlist

Use the Layer Lab sample scene and screen prefabs as references, not as scenes to ship wholesale. Keep the game UI focused on the GDD's readable tabletop-railway direction.

| UI role | Selected asset/reference | Rendering and reason |
| --- | --- | --- |
| Main menu and action buttons | `Prefabs/Prefabs_Component_Buttons/Button_Square01_Sky.prefab` / `ResourcesData/Sprites/Components/Button/Button_Square01_Sky.png` | Nine-sliced (`spriteBorder` 35/41/36/37); use `Image.Type.Sliced` when resizing while keeping the rounded corners intact. |
| Panels and level cards | `Prefabs/Prefabs_Component_Frames/BasicFrame_Round12_Navy.prefab` / `ResourcesData/Sprites/Components/Frame/BasicFrame_Round12.png` | Nine-sliced (`spriteBorder` 18 on each side); suitable for resizable panel/card frames. The front end tints the neutral frame to its paper palette. |
| Level-select layout reference | `Prefabs/Prefabs_DemoScene_Panels/Stage_Select_Type1.prefab` and `Stage_Select_Type2.prefab` | Reference composition only; build Checkmate Express route cards from the neutral frame rather than copying character-game content. |
| Options and controls layout reference | `Prefabs/Prefabs_DemoScene_Panels/Popup_Setting.prefab` | Reference for grouping settings; the game keeps its own persistent options screen. |
| Master volume control | `Prefabs/Prefabs_Component_Sliders/Slider_Basic01_White.prefab` | Use the pack's Slider component/prefab for the audio-volume control and resize its RectTransform; tint its navy track rust and its white fill cream to fit the chosen palette. |
| Small navigation/action icons | `ResourcesData/Sprites/Components/Icon_PictoIcons/128/Pictoicon_Control_Play.Png`, `Pictoicon_List_0.Png`, `Pictoicon_Setting.Png`, `Pictoicon_Home_0.Png`, `Pictoicon_Arrow_Backward.Png`, `Pictoicon_Sound.Png`, `Pictoicon_Display.Png` | Flat pictograms, tinted with the same ink/rust palette and rendered as simple Images with `preserveAspect`; do not stretch to fill buttons. |
| Display font | `ResourcesData/Fonts/LilitaOne-Regular SDF.asset` | Rounded display family without the baked outline variant, keeping small instructional copy readable. |
| Placeholder-level navigation/HUD affordance | `Pictoicon_Arrow_Backward.Png` and `Pictoicon_Home_0.Png` | Use on the route-back and main-menu actions; `Play_Type1.prefab` is only a HUD-layout reference, not a copied gameplay HUD. |
| Display-only route illustration | No source sprite | Compose a non-interactive checker/track motif from simple UI shapes so the illustration does not imply implemented board mechanics. |

`Button_Circle147_Navy.png` has no sprite border and is therefore a fixed-size asset; do not set it to sliced. Before adding another visual family, check both sprite border metadata and the Image component's rendering type in the prefab.

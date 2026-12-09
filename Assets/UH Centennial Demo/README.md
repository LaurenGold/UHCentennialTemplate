# University of Houston Centennial Games · Track 3

Build your own scene content for the projection wall. The three UH props are classroom examples. Replace them with your own assets and leave the examples out of your submission.

## Student workflow

1. Open `Assets/Scenes/UHCentennialDemo.unity` 
2. Expand **UH Centennial - Track 3 Props** in the Hierarchy. Disable or remove the three example instances inside that group.
3. Import your own assets into `Assets/Student Props/`. Add your prop instances as children of **UH Centennial - Track 3 Props**, on the **Default** layer. Edit the transforms and materials of your own props to compose the view.
4. Preview your work in **Game → Full HD (1920 × 1080)**.

## What you can edit

Edit the contents of **UH Centennial - Track 3 Props** and the assets you add under `Assets/Student Props/`. Create any new materials for your props there. KEEP EVERYTHING ELSE AS PROVIDED. That includes **Perspective Camera**, **Orthographic Camera**, and the projection surface.

## How the demo works

The Perspective Camera renders the props into the 1920 × 1080 `ProjSurfaceTex` Render Texture. The wall displays that texture, and the Orthographic Camera shows the wall in Game view. Use the scene view to drag the player around and onserve the Game View to see what your player can see through the portal.

# Geko's Better Armour

Brings back realistic plate hitboxes, like the ones Tarkov had for a while before they got simplified.

In the current game a front plate covers pretty much the whole chest, and shots to the armpits or collarbones count as hitting it too. That leaves you with either beating the plate or going for the head and legs, which is especially bad for SMGs.

With this mod:

- Plates are about as big as the real ones. The different types have different sizes again
- Armpits and collarbones are only protected by soft armour, if there's any there
- To make up for it, shots to the parts of the chest that a plate wouldn't cover do less damage (x0.7 by default)

It applies to everyone, you included. You can leave bosses out of it if you want.

Everything can be changed in the F12 menu, even in the middle of a raid.

## Installation

Client only, extract the archive in your SPT folder. Requires SPT 5.0

## Building

Requires the .NET 10 SDK, but no SPT install

    dotnet build -c Release

Debug builds have an extra "Debug" section in the F12 menu. It can draw the plates people are wearing, show your hits on screen, put a test dummy in the hideout shooting range and let you use weapons everywhere in the hideout

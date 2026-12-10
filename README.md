# Cube Survivor

A small 3D arena game made with cubes. You move a blue cube around a walled arena while red enemy cubes chase you and hurt you when they touch you. Pick up the green potions to heal and stay alive as long as you can.

## Controls

- **WASD** or **arrow keys**: move
- Health changes are shown in the Unity **Console**.

## Roles

- **Main character** = `PlayerMovement` (the blue cube, moved with the keyboard)
- **Protected value** = `Health` in `PlayerHealth` (always between 0 and max health; `IsAlive` and `IsFull` are calculated properties)
- **Decreases it** = `Enemy` (red cubes that chase the player and deal damage on touch)
- **Increases it** = `HealthPotion` (green pickups that heal the player)
- **Data class** = `EnemyType` (name, damage, speed, attack delay; each enemy creates one with `new EnemyType(...)`)

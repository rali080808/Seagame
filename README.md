# SeaGame

The player controls a jellyfish whose goal is to stay alive as long as possible while a glowing pufferfish chases her. There is a special safe zone where the jellyfish is protected, but while she stays there her seaweed supply decreases, and so do her lives. She starts with 3 lives, but by collecting seaweed and diamonds she can have up to 5. Every 5 pieces of seaweed add 1 life, and a single diamond is also worth 1 life. If the fish, the crab, or a piece of falling trash touches her, she loses a life.

The fish cannot pass through the rocks - they are its obstacles - but during the game, if a falling object lands on a rock, the rock disappears. If a falling object hits the fish or the crab, their speed is reduced. If the fish or the crab picks up seaweed, their special abilities activate: their speed increases for a limited time, and the fish also grows larger.

## Difficulty levels

The game has 3 difficulty levels.

**Easy** - the fish simply moves in the jellyfish's direction, without considering whether it will run into an obstacle.

**Medium** - the fish computes the shortest path to the jellyfish using a wave propagation algorithm (BFS) and follows it; a new path is only calculated once the previous one has been completed. This means the jellyfish can deliberately lure the fish from one end of the playing field to the other, knowing it won't turn back toward her until it has finished traversing the path it already computed.

**Hard** - the path is computed the same way, but the fish looks for a new path after completing half of the current one, so it doesn't waste time on detours if the jellyfish has moved somewhere completely different in the meantime.

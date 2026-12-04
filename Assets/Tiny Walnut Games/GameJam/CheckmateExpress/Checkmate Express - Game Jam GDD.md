Checkmate Express

Master Game Design Document (working title). Weekend game jam build. Theme: Trains. Limitation: "Control the environment."

Table of contents (updates when the document opens)
# 1. One-Line Pitch
A chess puzzle game where you never touch a piece. Instead, you slide the railway tiles beneath the board, and your trains roll along whatever track you lay. Reshape the rails until the enemy King's locomotive has nowhere left to run: checkmate.
# 2. How the Idea Hits the Jam Brief


| **Brief element** | **How Checkmate Express answers it** |
| --- | --- |
| Theme: Trains | Every chess piece is a train car or locomotive. Pieces only move by riding track. |
| Limitation: Control the environment | The player has no direct control over any piece. All agency is in moving the ground (track tiles). |
| Hook | Chess knowledge is useful but not required. The puzzle is spatial: "what track layout forces mate?" |
The strongest selling point is that the limitation is not bolted on. The chess movement rules move from the pieces to the tiles, which flips a game everyone knows into something unfamiliar in one sentence.
# 3. Core Loop
1. Study the board: your trains, the enemy King's locomotive, and the tile grid.

2. Slide tiles. Each tile type moves only in its own pattern (see section 4). Each slide costs one move.

3. Pull the signal lever to commit the turn. Trains do not physically drive around: each one projects an attack beam (its headlight) along connected track. Beams already update live as tiles slide, so the lever is a dramatic commit, never a test that wastes a move.

4. Check the result: is the King in check, and does every escape track lead into danger or a dead end?

5. Mate within the move limit to clear the level. Fail, rewind, and try again.

Keep the simulation turn-based and deterministic. Trains never move in real time, so the game stays a readable puzzle rather than a reflex test.
# 4. The Tile System
The board is a grid (start at 6x6; the classic 8x8 is a stretch goal). Each cell holds a track tile. A tile carries a rail shape (straight, curve, junction, crossing, dead-end buffer) and a movement class borrowed from chess. The movement class decides how the TILE can be slid, not how a train moves.

| **Tile class** | **Visual cue** | **How the tile can be moved** | **Design role** |
| --- | --- | --- | --- |
| Rook tile | Square frame, cross-hatch | Slides any distance horizontally or vertically until blocked | Long straight corridors; the workhorse |
| Bishop tile | Diamond frame | Slides any distance diagonally until blocked | Awkward to place; makes players think in diagonals |
| Knight tile | Horseshoe stamp | Jumps in an L, over other tiles, into an empty slot | Precise placement; puzzle "aha" moments |
| King tile | Crown border | Moves one cell in any direction | Fine adjustments |
| Queen tile | Gold frame | Slides any distance in any of the eight directions | Rare and powerful; reward or late-game tool |
| Pawn tile | Plain, small rivets | Moves one cell forward only (toward the enemy side) | One-way pressure; cannot be taken back |
| Bedrock tile | Grey stone | Cannot move | Anchors the puzzle; stops sliding |
Sliding tiles need empty space, so every board has a few empty gaps (like a sliding-tile puzzle). Trains sitting on a tile ride along with it when it moves, which is a key interaction: moving the ground moves the piece.
## 4.1 Rail shapes
Straight, gentle curve, T-junction, crossing, and buffer stop. Every rail connects only through tile edges (north, south, east, west), so the track graph stays simple. Flipping a junction switch is free by default, which makes switches safe to experiment with and keeps the move budget for tile sliding; only the finale (level 8) makes switches cost a move.
# 5. Pieces as Trains


| **Chess piece** | **Train** | **How it attacks** |
| --- | --- | --- |
| King (enemy) | Royal locomotive | Moves only when in check, to a safe connected tile. If none exists, it is mate. |
| Rook | Freight engine | Beam runs along straight track only; stops at curves, junctions and trains |
| Bishop | Diagonal shuttle | Cut for the jam |
| Knight | Hopper car | Cut for the jam |
| Queen | Express engine | Beam follows any connected track, through curves and set switches; stops at trains |
| Pawn | Handcar | Attacks the next tile forward along track |
Attack is line of sight along rails, not movement. A train's beam travels along connected track until it hits a buffer stop, a gap, or another train. Friendly trains block each other and are never stacked on one tile, which keeps the board readable and enables blocking and escort puzzles. The enemy King is in check when a beam reaches it. Checkmate means the King is in check and every track leaving its tile leads into a beam, a buffer stop, or nowhere.

Jam scope: ship with only the enemy King plus Rook and Queen trains. The Rook's beam stops at curves and junctions while the Queen's follows them, which gives a clear contrast on the same graph. Bishop and Knight trains are cut; the Bishop and Knight tiles stay, because they only change how ground moves.
# 6. Win and Fail Conditions
- Win: the enemy royal locomotive is in checkmate when the signal lever is pulled.

- Fail: the move limit runs out, or the King reaches a station tile (its escape point).

- Stalemate: the King is not in check but has no safe track. Treat it as a fail, with a playful "Line closed" message, which teaches the rule.

- Always available: unlimited undo and a full restart. Puzzle games live or die on fast retries.
# 7. Level Plan (Jam Scope)


| **Level** | **Name** | **Teaches** | **Board** |
| --- | --- | --- | --- |
| 1 | First Departure | Sliding Rook tiles; lever; check | 4x4, one train |
| 2 | Dead End | Buffer stops block escape | 4x4 |
| 3 | Diagonal Line | Bishop tile movement | 5x5 |
| 4 | Junction Box | Flipping switches | 5x5 |
| 5 | Riding the Ground | Moving a tile carries its train | 5x5 |
| 6 | The Knight Shift | Knight tile jumps | 6x6 |
| 7 | Two-Engine Mate | Coordinating two trains; friendly trains block beams | 6x6 |
| 8 | Royal Timetable | Everything combined; switches now cost a move | 6x6 |
Eight handcrafted levels is a realistic jam target. If time runs short, ship levels 1, 2, 3, 5, 7 and 8.
# 8. Controls and UX
- Click or tap a tile to select it. Legal destinations glow.

- Click a glowing cell to slide the tile there.

- Space bar or the big lever button: commit the turn and resolve check or checkmate.

- Z: undo. R: restart level.

- Attack beams are drawn live in red along the track and update the moment a tile slides or a switch flips. Hover a train to highlight its own beam.

- Show a "check" warning on the King's locomotive (flashing lamp, steam whistle).

Readability is the biggest risk with this idea, because the player has to track two rule sets at once (how tiles slide and how trains travel). The legal-move glow and the attack-line preview do most of the teaching.
# 9. Art and Audio Direction
Art: a tabletop model-railway look, viewed top-down or at a slight isometric angle. Tiles look like wooden board squares in a light and dark checker pattern with track printed on top, so the chessboard is always visible. Tile class is shown by a bold frame shape and icon, not by colour alone.

Audio: wooden tile clacks when sliding, rail clicks for switches, a whistle for check, and a long station bell for checkmate. Music: a calm loop, light ragtime or lo-fi.
# 10. Technical Plan
- Grid data model: each cell stores tile class, rail shape, rotation, and an optional train.

- Track graph uses cardinal connections only (N/S/E/W) and is rebuilt after every tile move or switch flip. Attack beams and King escape checks are simple walks over it; no train routing or pathfinding is needed.

- Levels stored as JSON: a grid of 3-character cell codes (tile class, rail shape, rotation; for example "RS0" is a Rook tile with straight track at 0 degrees, "..0" is an empty gap, "B-0" is bedrock) plus a separate list of train positions. All 8 levels can be authored in a text editor.

- Undo implemented as a stack of board snapshots (boards are tiny, so this is cheap and bug-free).
# 11. Weekend Schedule


| **When** | **Goal** | **Done when** |
| --- | --- | --- |
| Friday evening | Grid, tile sliding by class, undo | Can slide every tile type legally |
| Saturday morning | Track graph, attack beams, check detection | Rook train can check the King |
| Saturday afternoon | Checkmate and stalemate rules; levels 1 to 4 | First four levels beatable |
| Saturday evening | Placeholder art, UI glow, attack preview | A stranger can play level 1 unaided |
| Sunday morning | Levels 5 to 8, sound effects | Full run start to finish |
| Sunday afternoon | Polish, playtest, bug fixes, submit | Build uploaded with an hour to spare |
# 12. Risks and Cuts


| **Risk** | **Mitigation** | **Cut first if late** |
| --- | --- | --- |
| Two rule sets confuse players | One new rule per level; glowing legal moves; attack preview | Bishop and Knight trains (already cut) |
| Checkmate logic bugs | Test with tiny boards first; keep trains turn-based | Knight trains and hopper bridges |
| Not enough levels | Design on paper Friday night | Levels 4 and 6 |
| Art time | Flat shapes and icons first, polish last | Isometric view |
# 13. Stretch Goals
- Full 8x8 "Grand Central" board.

- Level editor and shareable puzzle codes.

- Star ratings for mating in the minimum number of moves.

- A versus mode where both players reshape the same rail network.
# 14. Design Decisions (Locked)
- Switch flipping is free by default; paid switches appear only in level 8 as a final twist.

- Friendly trains block each other and block beams; two trains never share a tile.

- The enemy King moves only when in check, fleeing to a safe connected tile. Optional variant: after each lever pull it advances one step toward its station, acting as a visible turn timer.

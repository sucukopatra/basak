# Research: how acclaimed puzzle levels are built

Goal: learn the structure behind well-regarded puzzle dungeons, then use those patterns (not their layouts) in our own level. Next step after this is `level-design.md`.

## What the brief grades, and where this research helps

| Brief asks for | Pattern from research that covers it |
|---|---|
| At least 5 section objectives | Dungeon sections built in the order introduce, develop, twist, conclude, plus an entrance or finale |
| Composition, highlighting the dominant | A central landmark (hub) visible from most of the level |
| Guiding the player | Landmarks, light, colour language, leading lines, breadcrumbs, framing |
| Descriptive story | Environmental (implicit) storytelling plus a few NPCs (explicit) |
| Consistent art style and post-processing | One dominant colour, high-key or low-key lighting by area (from the lecture) |
| Player, NPCs, enemies, ingredients | Zelda dungeons have all four: guards, a mini-boss that holds the key item, residents, keys and switches |

## Case studies

### Zelda: the lock-and-key vocabulary (Link's Awakening, A Link to the Past, Oracle games)
Mark Brown's *Boss Keys* series maps every Zelda dungeon as keys and locks:
- **Small keys:** many keys, many locks. Any key opens any small-key door in that dungeon.
- **Boss key:** one key, one lock (the final door).
- **Key item (the dungeon's tool):** one key, many locks. Every obstacle it removes is a "lock".
- A fairness rule Brown found in Link's Awakening: when you face several locked doors, the dungeon always holds at least that many keys.
- Link's Awakening is praised for using backtracking well. You return to rooms you already know and use them differently.
- Minish Cap is the warning example: bad hint delivery makes good puzzles feel unfair.

### Ocarina of Time: Forest Temple and Water Temple
- **Forest Temple** was the first dungeon the team designed. They planned dungeons "like houses" on architecture-style CAD sheets. It is a manor with interconnected wings, and some rooms twist in M. C. Escher-like ways. Downside: long-time players still report getting lost in the twisted corridor on the way to the bow. A disorienting space needs a clear landmark.
- **Water Temple:** most OoT dungeons are linear: you find a key, and the lock is in the next room. The Water Temple is the exception. You raise and lower the water across the *whole* dungeon, so every room has several states. It is the most polarising dungeon in the series and was changed for the 3DS remake to be easier to follow. The idea is great, but the player needs help tracking which state the dungeon is in.

### Majora's Mask: Stone Tower Temple
- You flip the entire temple upside down. The same rooms become new puzzles: ceilings turn into floors and the routes change.
- Critics see it as the series' high point for one mechanic changing everything. Brown calls dungeons where the space itself is the puzzle "brutally difficult to design" but "incredibly satisfying".

### Twilight Princess: Snowpeak Ruins and Lakebed Temple
- Brown notes Twilight Princess dungeons are simpler and more linear. That leaves room to layer one complex idea on top.
- **Snowpeak Ruins** is a mansion where people live: a yeti couple, one cooking soup and the other marking rooms on your map. The residents are the guidance system and the story at the same time. Good model for "NPCs that guide".
- **Lakebed Temple:** you turn rotating staircases to redirect water through the building. Brown describes this kind of dungeon as one big interconnected piece of architecture.

### Skyward Sword: Ancient Cistern and Sandship
- Both are "puzzle box" dungeons (see the rules below).
- **Ancient Cistern:** a bright temple above and a cursed basement below. You lower a giant statue to move between the two halves. The two states are also a story contrast between heaven and hell.
- **Sandship:** a time-shift stone switches parts of the ship between a ruined present and a working past.

### Breath of the Wild: Divine Beasts and shrines
- Director Fujibayashi wanted a dungeon "that moves". Each Divine Beast is a giant machine you tilt or rotate from a map screen, which is a real-time descendant of Stone Tower.
- Brown: being able to manipulate the whole beast allows creative navigation, but it also makes some puzzles too easy. Common criticism: the Beasts are short and look alike.
- **Shrines** are tiny one-idea puzzle rooms. They are a good model for a single section of our level.

### Outside Zelda
- **Portal / Portal 2 (Valve):** "checklisting": break a mechanic into the parts a player must understand, then teach each part in its own room before combining them. Lasers replaced bouncing energy balls because a beam stays visible and shows what it will hit. Writer advice: "give the obvious time to become obvious". The narrator speaks at the start and end of a puzzle, never while the player is thinking. Playtesting started in week one with rough rooms.
- **The Witness:** puzzles teach their own rules with no words, using many small epiphanies. Some puzzles hide in the scenery itself, so the environment *is* the puzzle.
- **Ico:** design by subtraction: cut anything not essential. The goal (escape the castle) is clear, while the story is left for the player to piece together. The camera pulls back to show where you've been and hint at where you're going. You return to earlier areas from new angles, and quiet empty spaces make the castle feel like a real place.
- **Tunic:** a Zelda-inspired world full of shortcuts that loop back to known places. The fixed camera hides paths, so finding a hidden shortcut feels like a secret. Manual pages found in the world teach mechanics and story.

## Patterns that keep coming back

### 1. One tool, taught in four beats
Nintendo's *kishōtenketsu* structure (Koichi Hayashida, Mario 3D Land/World) works the same way as a Zelda dungeon item:
1. **Introduce:** show the mechanic in a safe space.
2. **Develop:** harder uses, combined with things the player already knows.
3. **Twist:** use it in a way that changes how the player sees it.
4. **Conclude:** a final test, usually the boss, which needs the tool.

Unity's level design guide says the same thing in three steps: show it, let the player try it safely, then challenge them.

### 2. A global state the player changes ("puzzle box")
The best-regarded dungeons (Water Temple, Stone Tower, Lakebed, Ancient Cistern, Sandship) all have one switch that changes the whole level. Brown's rules for making it work:
- The switch is in a **different room** from what it affects (otherwise players just flick it until something happens).
- The player **can't see the whole dungeon at once**, so they have to reason about it.
- The player can **switch back and forth**.
- Each state **opens some paths and closes others**.

### 3. Hub and spoke, plus a mental map
A central room you return to repeatedly holds the mental map together. Spokes branch off and shortcuts loop back to the hub. This is the fix for the Water Temple and Forest Temple "I'm lost" problem.

### 4. Guiding without telling
From the Unity guide, the course and common level design practice:
- Start the player **facing the right way**, with the goal in view.
- **Landmark ("weenie")**: something tall and unique visible from everywhere. Use reward and denial: show it, hide it on the route, then reveal it closer.
- **Light** on exits, objectives and the first appearance of each enemy. Players move toward brightness, so never hide objectives in the dark (lecture).
- **Colour language**: one consistent colour means "interactive" or "this is the mechanic".
- **Leading lines** (pipes, rails, cracks, water channels) only guide where the player has a real choice.
- **Breadcrumbs**: repeated small objects along a route.
- **Movement and sound**: birds, falling water, an NPC walking ahead.

### 5. Story in the space
Snowpeak's residents, Ico's empty castle and the Ancient Cistern's heaven/hell split all tell their story through the space. The lecture's who/what/where/when questions and the implicit/explicit split apply directly here.

## Mistakes to avoid
- **State confusion** (Water Temple): always show the current state somewhere visible from the hub, such as water marks, lit or unlit braziers, or a big indicator.
- **Disorientation** (Forest Temple twisted corridor): every confusing space needs a landmark or a view back to the hub.
- **Bad hints** (Minish Cap): a puzzle is only fair if the clue is visible before the player needs it.
- **Too easy, too short** (Divine Beasts): a global mechanic that solves everything for you removes the puzzle.
- **Over-subtraction** (Ico, by Ueda's own admission): cutting too much can leave a section empty of anything to do.

## What this means for our level (inputs for `level-design.md`)
- One original mechanic that works both as a **tool** (taught in four beats) and as a **global state switch**.
- A **hub** with a dominant landmark, branches for the sections, and shortcuts back.
- **5+ section objectives** in this order: entrance (hook and story), get the tool (mini-boss), develop, twist (the state change), finale (boss or escape).
- NPCs who guide and carry the story; enemies introduced under light, one type at a time.
- Each section's lighting and colour follows one dominant palette, with the state change as a visible mood shift.
- Scope it like a BotW shrine set around a hub, not a full 3D Zelda dungeon. Each section should be a single readable idea.

## Open questions for the design step
- What is our mechanic? (Must be original, not water level or flipping.)
- Theme and story: who, what, where, when.
- Art style and palette: realistic, stylised or low-poly? Depends on what assets we can find.
- Group size and deadline (this decides scope).

## Sources
- Mark Brown, *Boss Keys* coverage: [Game Developer](https://gamedeveloper.com/design/take-a-close-look-at-the-level-design-of-some-exceptional-i-zelda-i-games), [Kotaku](https://kotaku.com/a-look-at-how-zelda-dungeons-are-designed-1787085981), [Room Escape Artist](https://roomescapeartist.com/2017/09/10/boss-keys-analysis-zelda-dungeons/), [Link's Awakening transcript](https://amara.org/subtitles/sA8tGCZJvrxP/en-gb/1/download/The%20Legend%20of%20Zelda%20Links%20Awakenings%20dungeon%20design%20%20Boss%20Keys.en-gb.txt), [Twilight Princess (Game Informer)](https://gameinformer.com/b/news/archive/2017/01/21/latest-boss-keys-video-dives-into-the-intricate-simplicity-of-twilight-princess-39-dungeons.aspx), [Divine Beasts (Kotaku)](https://kotaku.com/an-in-depth-look-at-breath-of-the-wilds-divine-beasts-1822234173)
- Puzzle box dungeons: [Diplograph notes](https://diplograph.net/notes/games/puzzle-design/zelda-puzzle-box-dungeons), [Zelda Dungeon](https://www.zeldadungeon.net/check-out-this-video-exploring-the-zelda-series-puzzle-box-dungeons/), [Brown's video](https://www.youtube.com/watch?v=pwHqY_4nsJ4)
- Ocarina of Time: [OoT development interview, dungeons](https://www.zeldadungeon.net/wiki/Interview:Ocarina_of_Time_Development_-_Dungeons_Part_1), [Forest Temple (Zelda Dungeon)](https://www.zeldadungeon.net/?p=10887), [OoT dungeons ranked (Game Developer)](https://gamedeveloper.com/audio/ocarina-of-time-dungeons-ranked-part-1), [Verticality in OoT (Source Gaming)](https://sourcegaming.info/2018/09/20/holism-verticality-in-the-legend-of-zelda-ocarina-of-time/)
- Stone Tower: [Zelda Dungeon](https://www.zeldadungeon.net/?p=25184), [Inverted symmetry](https://www.zeldadungeon.net/dungeon-week-the-inverted-symmetry-of-stone-tower-temple/)
- BotW: [Fujibayashi on the Divine Beasts](https://www.zeldadungeon.net/?p=126551), [Nintendo Life](https://www.nintendolife.com/news/2018/01/return_to_breath_of_the_wilds_divine_beasts_with_the_latest_boss_keys_analysis_vid)
- Kishōtenketsu: [Wikipedia: Koichi Hayashida](https://en.wikipedia.org/wiki/Koichi_Hayashida), [Engadget](https://www.engadget.com/2015/03/17/super-mario-3d-world-design/), [MCV](https://www.mcvuk.com/development/video-nintendos-level-design-secrets-in-four-steps)
- Portal: [Game Informer, making a test chamber](https://gameinformer.com/b/features/archive/2010/03/17/thinking-with-portals-making-a-test-chamber.aspx), [GDC 2012 (Game Developer)](https://gamedeveloper.com/design/gdc-2012-i-portal-2-i-making-a-sequel-to-a-perfect-game), [GDC 2008 post-mortem](https://cdn.fastly.steamstatic.com/apps/valve/2008/GDC2008_PortalPostMortem.pdf)
- The Witness: [TIME interview](https://time.com/4355763/the-witness-jonathan-blow-interview), [PC Gamer review](https://pcgamer.com/the-witness-review)
- Ico: [Film Stories](https://filmstories.co.uk/features/ico-level-design-when-less-is-more/), [GamesRadar](https://gamesradar.com/why-icos-castle-feels-real-place), [GDC 2020 narrative review](https://media.gdcvault.com/gdc2020/GameNarrativeReview/Lawrence-Le-Ico-paperGame%20Narrative%20Review.pdf)
- Tunic: [Unity blog](https://blog.unity.com/games/smoke-mirrors-and-scrolling-textures-behind-the-scenes-of-tunic), [Game Informer](https://www.gameinformer.com/2022/05/30/tracing-threads-the-making-of-tunic), [GameSpot](https://Www.Gamespot.com/articles/tunics-in-game-manual-gives-mechanical-importance-to-collectibles/1100-6509945/)
- Guiding the player: [Unity, level design basics](https://unity.com/blog/level-design-basics), [Leading lines in Ethan Carter (Game Developer)](https://gamedeveloper.com/design/guiding-the-player-leading-lines-in-quot-the-vanishing-of-ethan-carter-quot-), [GMTK, Why Nathan Drake doesn't need a compass](https://amara.org/subtitles/xwcncEJkgSYU/en/2/download/Why%20Nathan%20Drake%20Doesnt%20Need%20a%20Compass%20%20Game%20Makers%20Toolkit.en.txt)
- Course: `../lecture-transcript.md` (story, art direction, colour, lighting)

---
name: fm-season-notebook
description: Keep the user's Football Manager 27 season notebook, an Obsidian vault on their computer that carries what's learned from one chat to the next, using the football-manager MCP tools (list_notes, read_notes, search_notes, write_note, plus get_matches, get_match, get_team and get_live_match for the facts). Use when the user asks to remember, note, record or write something down about their save, to review a match and keep the lessons, to write up a season or a run of games, to start a notebook for a club, or asks what was learned, planned or noted before about an opponent, a player, a tactic or the season.
---

# FM season notebook

The notebook is the save's memory: the game keeps results and numbers, the notebook keeps why things happened, what was
tried and what worked. It is an Obsidian vault the user reads and edits too. The other FM skills read it before advising
and add to it after; this skill is for keeping it directly.

## Layout

One folder per club, named as the game names it:

- `<Club>/Club.md`: the standing picture. The board's expectations, the style and shapes that work, the key players and
  their best roles, lessons that hold across seasons. Kept current: read it, then rewrite it with `replace`.
- `<Club>/<Season>/Season.md` (season as `2026-27`): the aims (board and the user's own), the plan, and a `## Log` of
  dated lessons, newest last, added with `append`.
- `<Club>/<Season>/Matches/<yyyy-MM-dd> <Home> v <Away>.md`: one note per match the user wants kept: the plan, touchline
  notes, the result and the review.
- `<Club>/Opponents/<Team>.md`: how they play (home and away), their dangerous players, what worked against them, each
  meeting in one line.
- `<Club>/Players/<Name>.md`: players worth following: development, roles that work, issues.

Use Obsidian links: `[[Cardiff Draconians]]`, `[[Arwyn Walby]]`, so notes connect in the graph. Give match notes
frontmatter:

```
---
date: 2027-01-10
competition: Novira Cymru North
opponent: "[[Cardiff Draconians]]"
venue: home
result: W 2-1
shape: 4-4-2
---
```

## Reading

At the start: `list_notes` for the club's folder, then `read_notes` on `Club.md`, the season's `Season.md`, and the notes
the question touches (the opponent, the player, the last match notes). `search_notes` finds a name or an idea across the
vault. Say briefly what the notebook already holds before adding to it; treat what the user wrote as theirs: it can be
questioned, never quietly dropped.

## Writing

- **Facts with their evidence and date**: "2027-01-10 v [[Cardiff Draconians]] (W 2-1): their AMR Sam Cawley was their
  outlet (3 key passes); doubling him with ML on Defend stopped it after 60'." Not whole reports.
- **Lessons, not logs of everything**: what to repeat, what to avoid, against which kind of opponent, and how sure (one
  match or a pattern over several).
- **Append** to logs, match notes and opponents' records; **replace** only `Club.md` or a plan, and only after reading
  it, keeping what the user wrote.
- **Facts come from the tools**, never from memory: results and numbers from `get_matches` and `get_match`, styles from
  `get_team`, the season and club from the game.
- **Tell the user** what was written and where, in one line.
- Hidden attributes (personality, potential...) only go in when the user agreed to read them in this chat.

## Common requests

- **"Review the match and note it"**: `get_match` for the facts, compare with the plan in the match note (or the
  touchline notes), write the review into the match note, add the lesson to `Season.md`'s log and the opponent's note.
- **"Write up the season so far"**: `get_matches` for the record, the match notes for the story; update `Season.md`
  (where the season stands, what's working, what isn't) and `Club.md` if something holds for the long run.
- **"Start a notebook for this club"**: create `Club.md` from `get_squad`, `get_tactics`, `get_finances` and the board's
  aims as the user gives them or the inbox shows them, and the season's `Season.md`.
- **"What do we know about X?"**: `search_notes` for X, then read the notes found.

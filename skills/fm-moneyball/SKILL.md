---
name: fm-moneyball
description: Review what the user's Football Manager 27 club spends on its players and staff against what it gets back, and find cheaper or better replacements, using the football-manager MCP tools (get_finances, get_profitability, get_squad, get_staff, get_role_fit, get_competition_stats, get_competitions, run_player_search, get_scouted_players, run_staff_search, get_staff_candidates, get_scouting, shortlist_player, offer_trials, search_database, get_inbox, list_notes, read_notes, write_note). Use when the user asks about value for money, their wage bill, cutting or optimising costs, overpaid or underused players, who to release or replace, cheaper or better replacements, free agents worth a trial, whether their staff are good enough for their jobs, how to spend a small budget better, or how to make the club profitable: why it loses money, how to break even month to month, where the money goes each month, or whether the board's forecast is believable.
---

# FM moneyball

Turn the game's own numbers into a verdict on what the club gets for its money, and a short, ranked list of moves:
who costs more than they give, who should replace them, and which staff jobs are worth paying for. The aim is not
always to spend less: it is the most quality per pound (or dollar), within the board's budgets.

When the user asks how to make the club profitable, the same review answers it, with section 3's profitability
analysis leading: where each month's money goes, the monthly gap, and the savings and income that close it.

The user plays the game. Every tool here reads the live game, and the few that write (`run_player_search`,
`run_staff_search`, `shortlist_player`, `offer_trials`) do so only with `apply: true`, after a dry run and the user's agreement.
Releasing or selling players, ending staff contracts, offering contracts and hiring staff are the user's to do in
the game: recommend them, never claim to have done them. Never set `includeHidden` without the user's consent; it
shows what the game hides (personality, consistency, potential).

## 1. Gather

Read these, in parallel where you can:

- The notebook: `Manager.md`, `Club.md`, the season's `Season.md` and `Recruitment.md` (`list_notes` for the club's
  folder, then `read_notes`): how the user likes to work, earlier reviews, targets and moves already made or turned
  down, and the board's aims. Don't recommend again what the user already decided
  against without a new reason.

- `get_profitability` when the question is whether the club pays its way: the monthly gap, the last 12 and 3 whole
  months, the worst and best months, last month's spending by line marked lever or fixed, the income lines, and the
  board's forecast checked against the record. It does the sums: start from it rather than from the raw months.
- `get_finances`: balance, budgets (transfer and wage), the payroll against the wage budget, wages by squad status
  with the game's advised maximum for each, this and last season's income and spending lines, debts, the balance
  forecast, and month by month: this month so far and last month with their lines, about 15 months of income,
  expenditure, player salaries and net, the board's season forecasts (turnover, expenditure, wage costs, profit or
  loss), ticket prices and sponsorship deals. This is the money picture.
- `get_squad` with `includeContracts: true` and `includeStats: true`: each player's contract (kind, wage, end date,
  squad status, how happy he is with his playing time) and his season (appearances, minutes, average rating,
  goals, assists...). Add `includeAttributes: true` only when you need to compare a player with a replacement.
- `get_staff`: every staff member by department, role, contract and attributes, and the vacancies.
- `get_inbox` for today's date (its newest message) and anything the board has said about budgets or staff.

Then, for the positions that look weak or expensive, `get_role_fit` for how well the squad covers each role.

## 2. Read the data

- **Wages are display text with their period**, as the game writes them: `"$3.5K p/a"` is per year, `p/w` per week,
  `p/m` per month, in the user's currency. Convert to one period before comparing. The wages by squad status in
  `get_finances` are over the same period the game writes wages in (per year at a part-time club).
- **Non-contract and amateur players cost no wage**; they can leave at any time. A part-time or full-time contract
  is a commitment until its end date: releasing a player early means paying up the rest of it (or a settlement),
  so a contract that ends this summer is a much cheaper problem than one with two years left.
- **The advised maximum** for each squad status is the game's own guide. A player paid above it for his status, or
  paid as a starter while not starting, is the first place to look.
- **Attributes are 1-20.** At FM27's lower levels, bands matter more than single points: 1-3 Unsuited,
  4 Reasonable, then Competent, Average, Good, Very Good, Outstanding, Elite.
- **Staff attributes that matter by job**:
  - Assistant manager: Tactical Knowledge, Judging Player Ability, Motivating, Man Management.
  - Coaches: the coaching attributes of what they train (Attacking, Defending, Technical, Tactical, Fitness,
    Mental), plus Motivating and Determination.
  - Goalkeeping coach: Goalkeeping (shot stopping and handling).
  - Youth coaches and the head of youth development: Working With Youngsters.
  - Physios: Physiotherapy and Sports Science. A weak physio costs matches through injuries.
  - Scouts and the chief scout: Judging Player Ability and Judging Player Potential.
  - Analysts: Analysing Data, Tactical Knowledge.
  The user's own attributes are in their manager profile, not here.
- **Months.** `thisMonth` is so far, up to today: don't compare it with a whole month. `monthlyHistory` is dated by
  each month's first day; its `playerSalaries` are the player salaries line only, not staff salaries or bonuses
  (those are in the month's lines). Football money is seasonal: prize money, grants and end-of-season income land in
  a few months (often the season's last), and the summer has wages but no matches. Judge a month against the same month
  a year before, and judge the year on a whole season of months, never one month.
- **The board's forecast is a forecast.** Check it against the history: add up the last full season's monthly nets
  and compare them with the forecast profit. When they disagree by much, say so, and plan on the history.
- **Bonuses are a cost of their own**: appearance, goal and clean sheet bonuses can come close to the salaries at a
  small club. They're set in each contract, so they come down only at a renewal or a new signing.
- **Controllable and fixed costs.** Wages, staff, scouting and youth spending are the user's levers; ground
  maintenance, tax, league fees and debt repayments are not. Say which is which in the money picture.
- At small clubs a few pounds of wage buy a lot of quality, and a vacancy is often worse than a cheap hire.
  Cutting is one answer; replacing like for like at a lower wage, or better at the same wage, is usually the better
  one.

## 3. Analyse

### Players

For each paid player, put his cost against what he gives:

- wage against his squad status and its advised maximum;
- minutes and average rating against his wage, and against teammates of the same status;
- squad status against what actually happens (a "Regular Starter" with few starts, a "Rotation" player who starts
  every week and will want more money);
- contract end date: who to let run down, who to renew before he gets dearer, who is tied in too long;
- playing-time unhappiness: an unhappy player is a cost (morale, a transfer request) and often a cheap release;
- role fit (`get_role_fit`): is he the best of the squad in the roles the tactic uses, or cover that is paid like
  a starter?

Unpaid players count too: a non-contract player who plays well is the best value in the squad, and worth securing
before another club does.

### Staff

- Each staff member's key attributes for his job against the squad's level and against what the job market at
  this level offers. A goalkeeping coach with Goalkeeping 6 at a club whose keepers are 6-8 is not helping.
- Vacancies, and which of them the board has asked for. Filling one the board wants is worth more than its wage.
- Doubled jobs: two staff covering the same thing while another job is empty.

### Spending

- Payroll against the wage budget, and the room left for a new player.
- The balance and its projection: is the club losing money, and is the wage bill the reason?
- Last season against this one: what grew.

### Profitability

When the user wants the club to pay its way, or the club loses money:

- **The gap.** `get_profitability`'s `monthlyGap`, from the last whole months, and its worst months. That is what has
  to close. Read its `notes`: a part of a season misleads, since football money is seasonal.
- **Where it goes.** Its `lastMonthSpending`, biggest first, each marked `lever` or fixed. The marking goes by the
  line's name: check any line it can't know (a line named in another language, "other").
- **Where it comes from.** The income lines: gate receipts and match day income (they follow home matches and
  results), TV, sponsorship (the deals and when they end), grants, fundraising (often the board's, and the biggest
  line at a small club), prize money. Which of them the user can move, and which only follow results.
- **What closes it**, each with its monthly effect:
  - wage savings from the player and staff review above (a year's wage divided by 12);
  - bonuses brought down at the next renewals;
  - players sold or loaned out with their wages paid by the other club;
  - unpaid players (non-contract, amateur) in place of paid ones of the same level;
  - income the user can move in the game: friendlies (away at bigger clubs for a share of the gate), and asking
    the board through its budget screens (wage and transfer budget split, scouting budget);
  - results: a better league finish or a cup run raises gate, prize and TV money; spending that wins matches can
    pay for itself, and cutting that loses them can cost more than it saves.
  The ticket prices and sponsorship deals are there to read; whether the user can change them depends on the
  club and the board, so say to check in the game rather than promising it.
- **The outlook.** The next months as the history says they'll go, then with the moves, until the season's end:
  when the balance turns, if it does.

## 4. Find replacements

Only for the players and jobs the analysis flagged.

### Players

- **Free agents**: `run_player_search` with `quickFilters: ["OutOfContract"]`, the positions, an age range and,
  where useful, the scouts' minimum grade. It replaces the filters on the user's search screen, so run it as a dry
  run first, show the plan, and apply only once the user agrees. Then `get_scouted_players` with
  `source: "search"` and `includeReport: true` for the scouts' estimated wage, value and verdict.
- **The league**: `get_competition_stats` on the user's league (and similar ones from `get_competitions`, of
  similar reputation) for the best performers by minutes, average rating and the position's key stats, with
  `includeOwnPlayers: true` to put the user's own players beside them.
- **What scouting already knows**: `get_scouted_players` from the recommendations, shortlist or a recruitment
  focus (`get_scouting` lists the focuses).
- Compare a candidate with the player he would replace on the same terms: role fit, attributes in bands, minutes
  and rating, and the estimated wage against the current one.
- To look closer at a candidate: `shortlist_player` or `offer_trials` (1-4 weeks), each as a dry run first (then
  `apply: true`, with `offer_trials` also given the dry run's count as `expectedPlayers`) and
  only with the user's agreement. A trial costs nothing and shows the player in training.

### Staff

For each weak or empty job, one at a time:

1. `run_staff_search` with the job (`role`; `Physio` also covers a head physio, `Scout` a chief scout),
   `outOfWorkOnly: true` (they start at once, with no compensation to pay a club) and, rarely, a `minReputation`.
   It replaces the filters on the user's staff search screen, so run it as a dry run first, tell the user what
   their search held, and apply only once they agree. One agreement can cover the searches for every job in the
   review: say which.
2. `get_staff_candidates`: the people found, best for the job first, rated on its key attributes (`keyScore`, their
   average), beside the club's own staff in that job (`current`) and whether each beats them (`betterThanCurrent`).
3. Shortlist the two or three best who beat the current holder clearly (a band or more on the key attribute, not a
   point), preferring the less known (`reputation`) when they're close: they cost less. Each candidate's `advice`
   gives the price to judge him by, from `wageToBeat` (what the current holder is paid): a better one is worth up to
   that wage; one about as good is worth it only for less, as a saving. Give the user that ceiling with each name.

When nobody out of work beats the current holder, say so: the job is fine as it is, and that's a finding too. The
game doesn't show what someone out of work would ask for: the user sees it when they approach them in the game.
If the tools say the staff search hasn't been built, ask the user to open Staff, then Staff Search, once in the
game. Without the tools, give the user the job, the key attributes and the minimum for each in bands (e.g.
"Physiotherapy Competent or better") to set in the game's staff search themselves.

## 5. Report

Keep it short and concrete. In this order:

1. **Verdict** in two or three sentences: is the money well spent, and the one or two biggest gains.
2. **Money picture**: balance, wage budget used and left, transfer budget, the monthly trend (a short table of
   the last months' income, expenditure and net), the board's forecast against the history, and which costs the
   user controls.
3. **Players**: a table of the paid players (name, status, wage, minutes, rating, contract end, verdict: keep,
   renew, replace, release, let run down). Call out the free value too.
4. **Staff**: a table of the jobs (who, key attributes, wage, verdict), with the vacancies the board wants first.
5. **Moves**, ranked by gain for the money: what to do, the evidence for it, what it costs or saves (per month and
   per year), and any replacement with his numbers. When profitability is the question, end with the outlook: the
   monthly net now and after the moves, and when the balance turns.
6. **To do in the game**: the releases, contract talks and staff hires the user makes themselves, step by step.
7. **Caveats**: what the data can't see (scouting knowledge is partial; estimated wages are the scouts' guesses;
   player wage demands rise with interest from other clubs; releasing a player may upset his friends in the squad).

Offer the next step as one question: run the free-agent search, search for staff for the weak jobs, shortlist the
candidates, or offer them trials.

Append the review's verdict and its ranked moves to the season's `Season.md` log with `write_note` (dated, with the
numbers behind them), and the moves the user later confirms making. Players scouted, shortlisted, trialled, signed or
turned down go in the season's `Recruitment.md`, one dated line each with the reason (and in the player's note when
he's one to follow). Tell the user in one line.

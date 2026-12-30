# AI coach: decisions

First version of the coach. It answers one question: **"Why did [exercise] stop progressing?"**
Guilherme made these decisions on 2026-12-27. Claude proposed the options and wrote this record.

## How it works

1. C# code compares the last 4 weeks of an exercise with the 4 weeks before.
2. The code decides: not enough data, progressing, or plateau.
3. For a plateau, or for progress with a flag (low volume or irregular training), the app finds the
   3 study summaries closest to the situation.
4. Claude receives the status, the flags, the average weekly sets, the missed weeks, the length of
   the period analyzed and those summaries. For each flag, it returns an explanation, one suggestion
   and the study behind them. The explanation is a probable cause for a plateau, and a warning for
   progress.
5. The code adds the full numbers of the analysis to the response. Claude never sees the 1RM or the
   gain.

This is RAG (retrieval-augmented generation): find relevant texts, add them to the prompt, then
generate the answer from them.

## Decisions

| Decision | Why | Alternative | Cost of this choice |
| --- | --- | --- | --- |
| Code calculates the numbers and decides if there is a plateau | Same input, same result, and unit tests can prove it | Let the model judge the raw workouts | The rules are ours to define and defend |
| A plateau is a gain below 2% in best estimated 1RM, last 4 weeks against the previous 4 | Simple to explain and test | Fit a trend line over all sessions | 2% is a product choice. Repeated 1RM tests typically vary by about 4% ([Grgic et al., 2020](https://pmc.ncbi.nlm.nih.gov/articles/PMC7367986)), so the coach should say "no clear progress in your data" |
| The limits are settings | They can change without code changes, and later by experience level | Constants in code | More settings to validate, done at startup |
| Fewer than 4 sessions in 8 weeks is "not enough data", answered without calling the model | The model can't invent a cause it is never asked for | Ask the model to admit uncertainty | The answer is a fixed message |
| With 4 or more sessions, at least 3 empty weeks is "irregular training" | Separates missed weeks from missing data | One rule for both | A product choice, like the 2% |
| 1RM is estimated with Epley: `weight × (1 + reps / 30)`. With 1 rep, it is the weight itself | Simple, widely used and easy to check by hand | Brzycki, which gives almost the same result up to 10 reps | It is an estimate, not a tested max |
| Sets above 12 reps don't count for the 1RM, but still count as volume | The more reps in a set, the less reliable the estimate | Use every set | Someone who only trains above 12 reps always gets "not enough data" |
| Both periods need a valid 1RM. Without one, the answer is "not enough data" | There is nothing to compare | Compare with older workouts | A 4-week break gives no conclusion |
| 5 or fewer working sets per week is "low volume", looking only at the current 4 weeks | The flag leads to the advice "add sets", which is outdated if the user already did | Flag it when either period is low | The limit is a product choice. Low volume in the previous period is only visible in the numbers the code adds to the response |
| Average weekly sets ignore empty weeks | Missed weeks already have their own flag. With them, `irregular-training.json` would drop from 10 to 5 sets and also look like low volume | Divide by all 4 weeks | The average describes the weeks trained, not the whole month |
| "Irregular" and "low volume" are flags, separate from the status | On a plateau they are probable causes; when progressing they are warnings | One status for each combination | The coach must read three values |
| OpenAI `text-embedding-3-small` creates the embeddings | Claude has no embeddings API. OpenAI has an official .NET library, and the cost for five texts is negligible | Voyage AI, whose .NET package is maintained by the community | A second provider and API key |
| Vectors stay in memory, compared with cosine similarity in our own code | Five texts need no database, and it shows how the search works | SQL Server 2025 vector columns, or a dedicated vector database | Embeddings are created again after each restart |
| The search text describes the status and the flags in sentences, with only the weekly sets and missed weeks as numbers | Embeddings compare topics much better than exact values. Claude gets the same sentences, so it can't misquote the other numbers | Include the 1RM and the gain | The wording affects both the search and Claude's answer, so changing it means running the real API checks again |
| Each study is embedded as its title and summary | The title states the topic clearly | Summary only | Changing either one changes the vector |
| A vector with only zeros throws an error | It has no direction, so its similarity is undefined. OpenAI should never return one | Count it as 0 similarity, which would tie every study and return the first files | One bad vector stops the search |
| The search returns the scores with the studies | They show why a study was chosen | Return only the studies | The app doesn't use them yet |
| The check with the real API runs only when `OVERLOAD_REAL_API` is `1`, and expects the right study in the top 2 | CI needs no key, and normal test runs make no paid calls. With five studies, a random top 3 would include the right one 60% of the time | Run it whenever a key exists | Someone must remember to run it after changing a summary or the search text |
| The texts are our own summaries of open-access studies | Answers can cite a real source | General fitness articles | Each summary must be checked against its study |

The chat model is a setting. It starts as Claude Opus 5.6, to be compared with a cheaper model later.

## What the evidence does not support

- **There is no standard definition of a plateau.** Ours is a product rule.
- **Training more often is not clearly better by itself.** At equal weekly volume, one review found
  no significant difference in strength
  ([Ralston et al., 2018](https://pmc.ncbi.nlm.nih.gov/articles/PMC6081873)). For irregular
  training, the coach should point to the weekly work lost in missed sessions.
- **Five short summaries would fit in one prompt.** Retrieval isn't required at this size. It
  proves search and citations before the library grows to full studies.

## Known limits

- **Slow, steady progress can count as a plateau.** The code compares the best 1RM of each period,
  so the 2% limit means 2% every 4 weeks. Adding 0.4 kg a week to a 100 kg lift gives about 1.6%
  between periods, a plateau, although the lift grows 2.8% from the first week to the last. This
  mostly affects experienced lifters, who gain slowly. We keep the rule because comparing the first
  week with the last would hide a recent plateau and let one bad day change the result. See
  [#53](https://github.com/guisena-git/overload/issues/53).
- **New users can look irregular.** Weeks before someone's first workout count as empty. A person who
  started 5 weeks ago and never missed a week has 3 empty weeks, enough for the "irregular training"
  flag.
- **The scores are close together.** In the check on 2026-12-29, the top 3 scores went from 0.46 to
  0.57, because every study is about strength training. They can rank the studies, but a minimum
  score would not work.
- **No study is about missed weeks.** For irregular training, `deload-week` comes first and
  `training-frequency` second. `deload-week` tested one planned week without training, so the coach
  must not use it as proof of what irregular training does.

## Sample workouts

There are no workout tables yet, so the coach reads `src/api/Overload.Api/Coach/SampleWorkouts`.
The workouts are fictional. Each file covers the 8 weeks before `asOf`, a fixed date that keeps
results the same whenever the tests run. Warm-up sets are included and marked.

| File | What it contains | Expected answer |
| --- | --- | --- |
| `low-volume.json` | 16 sessions, 4 working sets a week, no gain | Plateau, points to volume |
| `irregular-training.json` | 8 sessions, 4 empty weeks, 10 working sets in each trained week, no gain | Plateau, points to missed weeks |
| `low-volume-irregular-training.json` | 8 sessions, 4 empty weeks, 4 working sets in each trained week, no gain | Plateau, points to volume and missed weeks |
| `plateau-no-flags.json` | 16 sessions, 10 working sets a week, no gain | No explanation found |
| `progressing.json` | 16 sessions, 10 working sets a week, about 8% gain | No plateau |
| `progressing-low-volume.json` | 16 sessions, 4 working sets a week, about 9.5% gain | No plateau, warns about volume |
| `progressing-irregular-training.json` | 8 sessions, 4 empty weeks, 10 working sets in each trained week, about 8.8% gain | No plateau, warns about missed weeks |
| `progressing-irregular-training-low-volume.json` | 8 sessions, 4 empty weeks, 4 working sets in each trained week, about 8.7% gain | No plateau, warns about volume and missed weeks |
| `little-data.json` | 3 sessions, 5 empty weeks | Not enough data to conclude |

`little-data.json` also meets the "irregular" limit on empty weeks, so the data check must come first.

## Study summaries

The files in `src/api/Overload.Api/Coach/Studies` credit the authors, with a link and license. A new
file starts as `"status": "draft"` and becomes `"verified"` after its summary is checked against the
study. A test fails if any study is still a draft.

All five were verified on 2026-12-29. Three others were removed:

| Study | Why |
| --- | --- |
| `rest-between-sets` | It measured muscle size, not strength |
| `training-to-failure` | It measured muscle size, not strength |
| `long-breaks` | It studied one planned 10-week break in untrained people. The coach compares only 8 weeks, so a break that long leaves nothing to analyze |

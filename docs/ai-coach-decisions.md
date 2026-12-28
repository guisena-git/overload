# AI coach: decisions

First version of the coach. It answers one question: **"Why did [exercise] stop progressing?"**
Guilherme made these decisions on 2026-12-27. Claude proposed the options and wrote this record.

## How it works

1. C# code compares the last 4 weeks of an exercise with the 4 weeks before.
2. The code decides: not enough data, progressing, or plateau.
3. For a plateau, the app finds the 3 study summaries closest to the situation.
4. Claude receives the numbers and those summaries. It returns a probable cause, the numbers
   behind it, one suggestion and its sources.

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
| OpenAI `text-embedding-3-small` creates the embeddings | Claude has no embeddings API. OpenAI has an official .NET library, and the cost for eight texts is negligible | Voyage AI, whose .NET package is maintained by the community | A second provider and API key |
| Vectors stay in memory, compared with cosine similarity in our own code | Eight texts need no database, and it shows how the search works | SQL Server 2025 vector columns, or a dedicated vector database | Embeddings are created again after each restart |
| The texts are our own summaries of open-access studies | Answers can cite a real source | General fitness articles | Each summary must be checked against its study |

The chat model is a setting. It starts as Claude Opus 5.6, to be compared with a cheaper model later.

## What the evidence does not support

- **There is no standard definition of a plateau.** Ours is a product rule.
- **Training more often is not clearly better by itself.** At equal weekly volume, one review found
  no significant difference in strength
  ([Ralston et al., 2018](https://pmc.ncbi.nlm.nih.gov/articles/PMC6081873)). For irregular
  training, the coach should point to the weekly work lost in missed sessions.
- **Eight short summaries would fit in one prompt.** Retrieval isn't required at this size. It
  proves search and citations before the library grows to full studies.

## Known limits

- **Slow, steady progress can count as a plateau.** The code compares the best 1RM of each period,
  so the 2% limit means 2% every 4 weeks. Adding 0.4 kg a week to a 100 kg lift gives about 1.6%
  between periods, a plateau, although the lift grows 2.8% from the first week to the last. This
  mostly affects experienced lifters, who gain slowly. We keep the rule because comparing the first
  week with the last would hide a recent plateau and let one bad day change the result.

## Sample workouts

There are no workout tables yet, so the coach reads `src/api/Overload.Api/Coach/SampleWorkouts`.
The workouts are fictional. Each file covers the 8 weeks before `asOf`, a fixed date that keeps
results the same whenever the tests run. Warm-up sets are included and marked.

| File | What it contains | Expected answer |
| --- | --- | --- |
| `low-volume.json` | 16 sessions, 4 working sets a week, no gain | Plateau, points to volume |
| `irregular-training.json` | 8 sessions, 4 empty weeks, 10 working sets in each trained week, no gain | Plateau, points to missed weeks |
| `progressing.json` | 16 sessions, 10 working sets a week, about 8% gain | No plateau |
| `little-data.json` | 3 sessions, 5 empty weeks | Not enough data to conclude |

`little-data.json` also meets the "irregular" limit on empty weeks, so the data check must come first.

## Study summaries

The files in `src/api/Overload.Api/Coach/Studies` credit the authors, with a link and license.
All start as `"status": "draft"`. Change it to `"verified"` after checking the summary against
the study. For `long-breaks.json`, only the abstract was read.

## Still to decide

- Which formula estimates the 1RM (Epley and Brzycki are common ones).
- How many weekly sets count as low volume.
- Whether average weekly sets include empty weeks. If they do, irregular training also looks like
  low volume.

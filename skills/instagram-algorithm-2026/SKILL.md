# Instagram Algorithm 2026 (instagram-skills)

Distilled from https://github.com/sergebulaev/instagram-skills (MIT, 9 skills) — cloned at `~/workspace/instagram-skills`. Full text lives in the clone: `references/algorithm-heuristics.md`, `references/hook-formulas.md`, `references/hashtag-strategy.md`. Learned 12 Nov 2026 for Fact Duniya shorts + Saarna reels. Use these rules whenever writing captions, hooks, hashtags or scoring Instagram content.

## Source status

Synthesized from Instagram's public ranking statements (Adam Mosseri), 2023-2026 algorithm explainers, and observed creator data. Numbers marked "reported" are community-measured, NOT officially confirmed. Each surface (Feed, Reels, Explore, Stories) has its own model, but the signals below generalize.

## Signal weights (relative reach impact)

| Signal | Weight | Note |
|---|---|---|
| Send / share (DM or reshare to story) | highest positive | "sends per reach" is the metric the algorithm leans on hardest in 2026 |
| Save | high | "I will come back to this" — drives reach for how-tos, lists, frameworks |
| Comment (esp. with author reply) | high | a real conversation is a strong quality signal |
| Reel watch time / completion / rewatch | high (Reels) | retention + rewatch decide the push |
| Profile visit then follow | high | the growth signal; payoff content earns it |
| Like | low | cheap affirmation, light reach |
| Negative: not interested / unfollow / hide / report | heavy penalty | one report outweighs many likes |

**Rule: optimize for sends, saves, comments — not likes.** Before posting ask: would a viewer send this to one specific friend, or save it to use later?

## First 30-60 minutes

- Opening window sets the trajectory. Early saves/sends/comments widen distribution to non-followers via Explore + Reels feed.
- Reply to early comments fast — author replies pull more comments and signal an active conversation.
- A Reel holding retention through the first 3 seconds in the opening test earns a wider push.

## Reach suppressors (avoid)

- Engagement bait ("comment YES", "tag 3 friends", "double tap if") is explicitly downranked.
- Reposted/recycled video with another app's watermark is suppressed in Reels.
- All-hashtag captions (20-30 tags at top) read as spam in 2026. 3-5 sized tags is the guidance.
- Aspect ratios outside 4:5 to 1.91:1 get cropped.
- High hide/unfollow/report rate collapses distribution fast.
- Mixed media in one carousel is rejected by the API outright.

## Reach amplifiers

- Sends are the lever: relatable truth, useful list, "you need to see this".
- Saves compound: lists, frameworks, how-tos keep earning reach for days via Explore.
- Reels with strong retention get pushed to non-followers hardest of any format in 2026. Original audio + on-screen text both help.
- Carousels get a second look: a viewer who doesn't swipe may see slide 2 on re-surface — longer tail.
- Replying to your own comments and DMs in the first hour keeps the conversation signal alive.

## Reels rules

- First 1-3 seconds decide reach: pattern interrupt + on-screen text hook + the point. No "hey guys, welcome back".
- Retention and rewatch are the goal. A loopable ending (last frame flows into first) lifts rewatch.
- On-screen text lets silent viewers get the hook and improves completion.
- Original or trending audio helps, but hook + retention matter more.
- No visible watermark from another video app.

## Carousels

- Slide 1 is the entire funnel: promise a payoff + open a loop, or nobody swipes.
- Front-load value: strongest item on slide 2-3, not slide 10.
- Optimal length 6-10 slides for teaching/list carousels; each slide one point, stands alone.
- Last slide earns the save + follow: one-slide summary (the saveable artifact) + one clear ask.
- Design for the 4:5 frame.

## Stories

- Stories do NOT drive reach to non-followers; they deepen existing followers.
- Resharing your feed post to your story is a send-equivalent signal.
- Poll/question/quiz stickers earn the taps that keep you at the front of the story tray.

## Timing

- US: weekdays 11 AM-1 PM and 7-9 PM, plus Sunday evening. B2B: Tue-Thu mid-morning/lunch. Global mixed: post when YOUR audience is online (check insights).
- Consistency beats raw frequency. 3-5 high-quality posts/week with steady cadence beats a daily dump of filler.
- Reels can be posted more often than carousels without fatigue (fresh non-follower audience each time).
- Fact Duniya's cadence is daily 6 PM IST — keep it, don't dump filler to hit 10/day.

## Hashtag strategy 2026

- The 30-hashtag wall is dead. **3-5 total**: ~2-3 niche (under 50k posts) + 1-2 mid (50k-500k) + at most 1 broad (500k-5M+).
- Niche tags rank for hours (slow churn); broad tags rank for minutes. Hashtags are topic labels now, not a discovery firehose.

## Hook formulas (IG1-IG10)

Each formula has a primary goal: saves / shares / comments / follows. Full skeletons in `references/hook-formulas.md`.

- IG1 Number-First Result (caption, saves) — lead with one concrete odd-precision result before the fold.
- IG2 Contrarian Truth (caption, shares) — overturn a belief.
- IG3 Relatable Cold-Open (caption, shares/comments).
- IG4 Mini-Story Confession (caption, comments).
- IG5 Listicle Carousel (carousel, saves).
- IG6 Before/After Transformation (carousel, saves).
- IG7 Myth-Buster Carousel (carousel, shares) — **closest match to Fact Duniya's surprise facts**.
- IG8 Steal-This Framework (carousel, saves).
- IG9 Pattern-Interrupt Reel (reel, shares/comments) — **closest match to Fact Duniya Reels**: first 1-3s interrupt + on-screen hook.
- IG10 How-I Reel Teardown (reel, saves/follows).

## Pre-publish checklist

- First 125 chars of caption stop the scroll alone.
- Em dashes ≤ ~1 per 100 words; no en dashes between clauses, no double dashes.
- No AI vocabulary cluster (3+ markers in one paragraph: leverage, fundamentally, significant…).
- At least one odd-precision number with a named referent where the claim allows it.
- 3-5 sized hashtags, at end or in first comment.
- 0-3 emoji, placed with intent.
- Carousel slide 1 promises + opens a loop; last slide pays off + asks.
- Media supplied and within limits (JPEG/PNG/WebP, no mixed media, 2-10 slides).
- Close is a landing or a specific save/send ask, not "what do you think?".
- One clear primary goal (saves / shares / comments / follows), not all at once.

## The 9 skills in the repo (for reference)

ig-audience-insights, ig-caption-writer, ig-carousel-planner, ig-content-planner, ig-hashtag-strategist, ig-hook-extractor, ig-humanizer, ig-profile-optimizer, ig-repurposer. All are caption/words skills — the user supplies the image or video. Every draft waits for approval before publishing.

## How this connects to cheat-on-content (Fact Duniya)

- SHR (send-worthiness) and SAV (save-worthiness) are their own rubric dimensions BECAUSE sends/saves are the top 2026 signals.
- HP maps to IG9 (pattern-interrupt Reel, first 1-3s) and the first-125-chars caption rule.
- SUR maps to IG7 (myth-buster) + IG2 (contrarian truth).
- Pre-publish checklist is the last gate before `cheat-publish`.

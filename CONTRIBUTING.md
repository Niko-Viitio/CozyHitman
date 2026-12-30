# Contributing to CozyHitman

## Setup (once per PC)
- Install Unity **6000.3.8f1** exactly. Paste this in your browser: unityhub://6000.3.8f1/1c7db571dde0
- Install Git for Windows (includes Git LFS, needed for locking) and GitHub Desktop
- In Git Bash, run once: git lfs install
- Make Git open Notepad instead of Vim: git config --global core.editor notepad
- GitHub: Settings > Emails > tick "Keep my email addresses private"
- Use the same name and email in Git Bash and GitHub Desktop, or your commits show up under two accounts. In Git Bash (the email is your `...@users.noreply.github.com` address from GitHub > Settings > Emails): `git config --global user.name "Your Name"` and `git config --global user.email "you@users.noreply.github.com"`
  In GitHub Desktop, check File > Options > Git shows the same, and File > Options > Accounts is your own account
- Accept the repository invitation from your email or GitHub notifications
- Make sure you see review requests. This is in your own GitHub account settings, not the repository's:
  click your profile picture (top right) > **Settings** > **Notifications** > under "Participating, @mentions and custom",
  tick **Email** and/or **GitHub** (or install the GitHub Mobile app). Your review queue is always at https://github.com/pulls/review-requested
- Clone to a short path without special letters or spaces, NOT inside Documents, Desktop or OneDrive
  (for example C:\Projects\CozyHitman)
- Cloning gives you the develop branch automatically (it's the repository's default branch)

## Branches
- main: released builds only. Never commit directly.
- develop: the team's working version. Never commit directly.
- feature/<issue>-<name>: one branch per task, made from develop (e.g. feature/12-police-ai)
- fix/<issue>-<name>: bug fixes, made from develop
- release/x.y.z and hotfix/x.y.z: handled by Jimi
- docs/<issue>-<name>: documentation-only changes (e.g. docs/37-github-templates)

## Daily routine
1. Check your review queue first: https://github.com/pulls/review-requested. Reviews come before your own task,
   so nobody stays blocked waiting for you
2. Switch to develop and pull: `git switch develop` then `git pull`
3. Pick your task on Trello (see "Trello" below): continue your card in **Work in progress**,
   or take a card from **Todo**, join it, assign yourself to its GitHub issue and move it to **Work in progress**
4. Create or switch to your task branch. Branch older than a day? Bring develop into it first (see below)
5. Lock shared scenes before editing them (see below)
6. Commit small and often, with clear messages ("Add police patrol route")
7. Push before you stop for the day
8. Open a pull request into develop when the task is done
9. After merge: move the Trello card to **Done**, pull develop, delete your local branch, unlock your files

Need something that was just merged into develop while you're in the middle of a task?
Commit your work first, then bring develop into your branch:
`git pull origin develop` (GitHub Desktop: Branch > Update from develop)

## Scenes and prefabs
- Every person has a sandbox: Assets/_Project/Scenes/Sandbox/Sandbox_<Name>.unity
  Only edit your own sandbox. Sandboxes are not part of the build.
  Unity often saves a scene just because you opened it: if GitHub Desktop shows changes to someone else's sandbox,
  right-click > **Discard changes** before you commit. If one slips into a pull request, its owner is asked to review it
- MainMenu, Level01 and UniversalTestScene are shared. Lock before editing, unlock after your PR is merged:
  git lfs lock Assets/_Project/Scenes/Level01.unity
  git lfs unlock Assets/_Project/Scenes/Level01.unity
- See who has what locked: git lfs locks --verify
- Build features as prefabs, test them in your sandbox, then drop the finished prefab into the real scene
- Prefabs are not lockable: tell the owner in the group chat before editing a prefab someone else made
- Scripts go in the folder of their feature (Player, Weapons, NPC, Vehicles, Heat, TimeOfDay, Contracts, UI, Core)
- In GitHub Desktop: Repository > Open in Git Bash to run the lock commands (first set File > Options > Integrations > Shell to Git Bash)
- Use the shared systems that already exist (e.g. the interaction system in `Scripts/Player/Interaction`)
  instead of building your own version. Ask the person who made it.

## Folders and .gitkeep
Git only stores files, not folders. An empty folder is never uploaded, but Unity's `.meta` file for it is.
Other people's Unity then finds a `.meta` without a folder, deletes it, and everyone sees a "deleted" change.

**Rule: if you commit a new empty folder, always put a `.gitkeep` file inside it.**
Unity ignores files starting with a dot, so `.gitkeep` gets no `.meta`.

In Git Bash:
```
touch Assets/_Project/Prefabs/Contracts/MyFolder/.gitkeep
```

In File Explorer (for GitHub Desktop users):
1. Turn on View > Show > File name extensions (otherwise the file becomes `.gitkeep.txt`)
2. Inside the folder: right-click > New > Text Document
3. Rename it to `.gitkeep.` (with a dot at the end). Windows removes the last dot and keeps `.gitkeep`
4. The file now shows up in GitHub Desktop's Changes list. Commit it together with the folder's `.meta`

When you add the first real file to a folder, delete its `.gitkeep`.


## Assets and repository size (no Git LFS storage)
- Commit only exported assets (.fbx, .png). Keep source files (.blend, .psd) on the shared drive
- Use uncompressed audio (.wav), not .ogg. Unity compresses audio on import, so .ogg would get compressed twice
- No single file over 50 MB. Ask Jimi first
- Try Asset Store packs in a separate test project first. Import only what you use, into Assets/Plugins
- TextMesh Pro is already in the project (`Assets/TextMesh Pro/`). Don't click "Import TMP Essentials" again,
  and don't move that folder: TMP needs it exactly there

## Unity rules
- Save in Unity before switching branches, pulling or discarding
- Always commit .meta files together with their assets
- Never commit Library/, Temp/, Logs/, UserSettings/
- Check the Changes list before every commit: Unity changes files on its own
- If a script shows as missing after a pull: do NOT save, ask Jimi
- Never hand-merge scenes or prefabs: keep one side and redo your change

## Issues
Every programming task starts as a GitHub issue. The issue number then follows the work all the way:
issue #5 → branch feature/5-... → pull request "Closes #5" → the issue closes automatically.

### When to create an issue
- Before you start any new task (feature, system, tool)
- When you find a bug, even if you can't fix it right now
- When you think of something that needs doing later
- Not needed for tiny things like fixing a typo

### How to create one
1. Check the existing issues first (Issues tab, search box), so nobody does the same task twice
2. Issues > New issue, then pick a template:
   - **📋 Task**: any new feature, system, tool or docs task
   - **🐞 Bug report**: something is broken
3. **Title**: short and clear, what will be done, e.g. "Police patrol AI"
4. **Fill in the form**. The Task form asks for the **Goal** (what this task adds and why), the **Tasks**
   (a checklist of steps) and **Done when** (how we know it works, e.g. "police walk their route in my sandbox").
   Fields marked with a red * are required
5. Click **Create**, and note the number (e.g. #5)
6. **Right sidebar** (after creating):
   - **Assignees**: who works on it. Assign yourself when you take the task
   - **Labels**: the template adds one for you: `enhancement` (Task) or `bug` (Bug report).
     Change it to `documentation` if the task is docs only.
     Then add **one area label** (`area: vehicles`, `area: player`...): it tells everyone which part of the game
     the issue is about, and clicking it lists every issue in that area. Put the same area label on your pull request
   - **Milestone**: the current milestone, so we see the progress towards it
7. **Trello**: make a card titled with the issue number first, e.g. `#5 Police patrol AI`,
   and paste the issue link on the card (in the description, or as an attachment)

Keep tasks small: about 1-3 days of work. Split bigger features into several issues.
Depends on someone else's task? Write `Blocked by #12` in the issue's Notes, so nobody starts it too early.

### Miro, Trello and GitHub: what goes where
Each tool has one job, so nothing is written twice:

| Tool | What lives there |
|---|---|
| **Miro** (technical design page) | Ideas, rough plans and technical design, before they become tasks |
| **Trello** | The task list: small cards, one per task, grouped by area |
| **GitHub** | The details of each task (the issue), the code, and the reviews (pull requests) |

An idea moves from Miro to a GitHub issue and a Trello card when someone is ready to plan it as a task.

### Trello
- **One task = one card = one issue.** The card title starts with the issue number (`#5 Police patrol AI`),
  and the issue link is on the card
- **Cards are small tasks; labels connect them to their area.** Each card is one task, never a whole area.
  Each area (Vehicles, Player economy, UI...) has one colored Trello label, and every card gets its area's label.
  All the cards with the same color belong to the same area, and **Filter** on the board shows just that area
- **Same area, same name and color in both tools**: the Trello label "Vehicles" matches the GitHub label `area: vehicles`
  and has the same color, so a card and its issue look alike
- **Same person on both**: the card's member and the issue's assignee are the same person
- **Lists**:

| List | Means |
|---|---|
| **Bugs** | New bug reports, not planned yet. Each has a GitHub Bug report issue and the red **Bug** label |
| **Todo** | Planned, not started. Free to take if nobody is on it |
| **Work in progress** | Someone is working on it. The card stays here while its pull request is in review |
| **Done** | Merged into develop. Features and bugs both end here |

Reviews are followed on the pull request in GitHub, not in Trello.

### Taking and handing back tasks
- Have **one** task in progress at a time (two at most). Finish or hand over before you take a new one
- Taking a free task: join the card, assign yourself to the issue, move the card to **Work in progress**, and say it in the group chat
- Not working on something any more? Comment on the issue where it stands, leave the card and the issue,
  and move the card back to **Todo**, so someone else can pick it up
- Stuck for more than a day? Comment on the issue and ask in the group chat. Don't wait silently

### Checking progress
| Question | Where to look |
|---|---|
| Who is doing what right now? | Trello: the **Work in progress** list |
| How far is the milestone? | GitHub > Issues > **Milestones**: percent of the milestone's issues closed |
| What is waiting for review? | GitHub > **Pull requests** (open ones), and your own queue at https://github.com/pulls/review-requested |
| What happened this week? | GitHub > **Insights > Pulse**: merged pull requests, opened and closed issues |
| Is a task stuck? | Its card has sat in **Work in progress** for days, or its issue and pull request have no recent activity |

### Working on the issue
1. Assign yourself to the issue, join its Trello card and move the card to **Work in progress**
2. Create the branch, named after the issue number:
```
git switch develop
git pull
git switch -c feature/5-police-patrol
git push -u origin feature/5-police-patrol
```
   - Bugs use fix/ instead: fix/7-player-falls-through-floor
   - Lowercase, words joined with hyphens, no spaces
3. Optional: on the issue page, under **Development**, link your branch
4. Mention the issue in commit messages if you like: "Add patrol waypoints #5"
5. Tick the task checkboxes in the issue as you finish them
6. Questions about the task go as comments on the issue

### Closing the issue
- Write `Closes #5` in your pull request description. Every pull request except tiny fixes needs one:
  without it the issue stays open and the milestone shows the task as unfinished
- After the merge, move the Trello card to **Done**
- When the pull request is merged into develop, the issue closes by itself and the milestone progress updates
- Don't close issues by hand unless the task was cancelled (then add a comment why)

### Found a bug but can't fix it now?
Create an issue with the **🐞 Bug report** template. It asks what happened, the steps to reproduce,
and what should have happened, and adds the `bug` label for you.
Then add a card to Trello's **Bugs** list with the issue number in the title and the red **Bug** label.

## Avoiding overlap
Two people changing the same thing at the same time costs the most time in a Unity project:
scenes and prefabs can't be merged by hand, so one person's work gets thrown away.

### Tasks
- **Nothing starts without a card and an issue assigned to you.** Check Trello and the issues first,
  so nobody builds the same thing twice
- **Stay in your area.** The areas follow the Code owners table below. Need to change something in someone else's area?
  Ask the owner in the group chat first. Often they make the change, or you agree who does what
- **Shared systems have one builder.** Interaction, inventory, combat (`IDamageable`, `AttackManager`) and similar
  systems are used by everyone but changed only by, or together with, their owner
- **Split tasks so they don't touch the same files.** If two tasks need the same file, do them one after the other
  (`Blocked by #12`), not at the same time

### Shared files
Some files are used by many features at once.
Before you edit one, **say it in the group chat**, keep the change small, and get it merged quickly.
Changes to `ProjectSettings/` or `Packages/` go in their own small pull request.

### Branches and merging
- **Short branches**: a branch should be merged within about 1-3 days. The longer it lives, the more it overlaps
- **Bring develop into your branch every morning** if your branch is older than a day (see Daily routine).
  You find conflicts early, while they are small
- **Two pull requests change the same file?** The one approved first is merged first.
  The other author then brings develop into their branch, checks it in Unity, pushes, and asks for a quick re-check
- **Merge conflict in a scene or prefab?** Never hand-merge it: keep one side and redo your change (see Unity rules)

## Pull requests, reviews and merging
**No pull request is merged without at least one approval.**

### Opening a pull request (author)
1. **Before opening**: make sure Unity's Console has no red errors, and that the Files changed list
   only contains what your task needs (with all .meta files)
2. **Open the pull request** into develop. The description is pre-filled from our PR template:
   fill it in, write the issue number after `Closes #`, and tick the checklist.
   Not finished yet? Open it as a **Draft pull request** and click **Ready for review** when it is
3. **Check the Reviewers box** in the right sidebar. GitHub fills in the code owners of the files you changed
   (see Code owners below). If nobody is listed, or only you (you changed only your own area),
   click **Reviewers** and add one teammate. One or two reviewers is enough
4. **Assignees: assign yourself.** The assignee is the person who merges, and that is you, the author
5. **Post the link in the group chat**, and paste the pull request link on the Trello card
6. **Keep pull requests small**: one task, ideally under about 20 changed files (not counting .meta).
   Big imports (art packs, packages, fonts) go in their own pull request, so the code stays easy to review

### Reviewing (reviewer)
1. **Answer within one working day.** Can't make it? Comment "Can't review this today",
   so the author asks someone else
2. **Code owners go first** in their own area. If the code owner hasn't answered in one working day,
   anyone in the team can review instead
3. **Check the Files changed tab**:
   - Only what the task needs, with .meta files. No surprise changes to Level01, MainMenu,
     someone else's sandbox, ProjectSettings or Packages
   - Uses the shared systems that already exist, instead of a new copy
   - Code is readable: clear names, no leftover debug logs or commented-out code
4. **Test it** if it changes gameplay: follow "How to test" in the description and the issue's **Done when**.
   Commit or stash your own work first, save in Unity, then:
   ```
   git fetch
   git switch feature/5-police-patrol
   ```
   Test in your sandbox, then switch back with `git switch` and your branch name.
   (GitHub Desktop: Current branch > pick the pull request's branch)
5. Choose **Review changes**:
   - **Approve**: looks good, the author can merge it. Don't merge it yourself
   - **Request changes**: something must be fixed before merging. Say clearly what
   - **Comment**: questions or suggestions that don't block merging. Start small, optional ones with "nit:"

### After the review (author)
- If changes were requested: fix them on the same branch, commit and push. The pull request updates
  by itself. Reply to each comment (or click **Resolve conversation**), then click **Re-request review**
- Disagree with a request? Reply in the conversation and agree on it with the reviewer, don't just merge

### Merging (author)
**The author merges their own pull request**, after it is approved. You know best when your work is ready,
which files you have locked, and what the team needs to hear about it.
1. **Merge only when** there is at least one **Approve** and **no open "Request changes"**.
   If someone requested changes, that person must approve (or re-review) first, even if someone else already approved
2. **Changes after approval**: small fixes the reviewer asked for (typos, names, a "nit:") can be merged straight away.
   Anything bigger (new logic, a scene or prefab change, new files): push it and click **Re-request review** first
3. **Merge on the same day it is approved**, or the next working day at the latest. An approved pull request that
   waits goes out of date and starts to overlap with other work. Away for longer? Say so in the pull request,
   and the reviewer may merge it for you
4. **Bring develop in first if GitHub says the branch is out of date** or has conflicts:
   `git pull origin develop` on your branch, check it in Unity, push. If anything beyond the conflict changed, re-request review
5. **Squash and merge**, check the commit message, Confirm. The branch is deleted automatically
6. Move the Trello card to **Done**, pull develop, and unlock your files
7. **After merging, post a short note in the group chat**, so everyone knows. Especially if the change
   affects others:
   - a package or imported assets (like TextMesh Pro)
   - project settings (input, tags, layers, physics)
   - a shared system others should use
   - changes to Level01, MainMenu or a shared prefab
   One or two lines is enough: what was added, and whether people should pull develop. 
   The **Affects the whole team?** checkboxes in the PR template remind you of this.

## Code owners
Each area of the project has an owner. `.github/CODEOWNERS` lists which folders belong to whom.
When your pull request changes files in someone's area, GitHub automatically adds them as a reviewer.
Their approval is not required: anyone in the team can still review, and the author merges, as above.
It just makes sure the person who knows that part of the game sees the change, and they are the first choice
to review it (see Reviewing above). Each area's docs in `Docs/` belong to the same owner as its code.

| Area | Owner |
|---|---|
| Vehicles | @NiemiJimi |
| Car radio | @JuliaVovenko |
| Interaction, inventory, audio | @JuliaVovenko |
| NPC (including the arms dealer) | @ialko007, @JuliaVovenko |
| Combat (attacks, damage, hits) | @ialko007 |
| Player (movement, player data) | @Alrop, @jelmiz1 |
| Contracts, HEAT | @jelmiz1 |
| UI | @KonstaKK |
| Weather, time of day | @RoniS02 |
| Your own sandbox scene | You |
| Everything else: Core, Weapons, Art, Environment, project settings, packages, `.github/`, this file | @NiemiJimi |

An area with two owners asks both of them to review. One review is enough.

**When does the owner get notified?**

| You do this | Owner notified? |
|---|---|
| Edit files in Unity, commit, or push your branch | No |
| Open a **draft** pull request | No |
| Open a pull request (or click **Ready for review** on a draft) | **Yes**, if it changes their files |
| Push more commits to an open pull request that touch another owner's files | **Yes**, that owner is added too |
| Merge | No |

To see who owns a file: open it on GitHub and hover over the shield icon above the code.
Taking over a new area, or someone joins or leaves? Update `.github/CODEOWNERS` and the table above in a pull request.

## Documentation
Technical documentation lives in the `Docs/` folder at the root of the repository (not inside Assets).

### When to write docs
If your task adds features or technical details (classes, methods, properties, how a system works)
that **other developers need to know to work with it**, write a document for it in `Docs/`.
When you change how a documented system works, update its document **in the same pull request**.

### Format
- Use Markdown (`.md`): GitHub shows it nicely formatted. Name files in lowercase with hyphens,
  e.g. `Docs/vehicle-system.md`
- Short and practical: one page per system is enough. A good structure:
  What it does / How it works / How to use it / Tuning values / Known issues / Owner

### How to add a document
**GitHub Desktop**:
1. On your task branch, open the `Docs/` folder (Repository > Show in Explorer)
2. Create the file and write it in a code editor (VS Code). If you use Notepad, turn its formatting off,
   or it adds `\` in front of `#` and `-`
3. The file shows up in Desktop's Changes list. Commit it with your other changes, push, done

**Git Bash**:
```
code Docs/vehicle-system.md
git add Docs/vehicle-system.md
git commit -m "Add vehicle system documentation"
git push
```

**On GitHub** (for docs-only changes): open `Docs/` on the develop branch > Add file > Create new file,
write it (Preview tab shows how it looks), then Commit changes > "Create a new branch for this commit
and start a pull request".

## Help
Ask Jimi before force-unlocking a file, deleting someone else's branch, or if Git does something unexpected.
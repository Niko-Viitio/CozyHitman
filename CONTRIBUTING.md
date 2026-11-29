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
1. Switch to develop and pull: `git switch develop` then `git pull`
2. Create or switch to your task branch
3. Lock shared scenes before editing them (see below)
4. Commit small and often, with clear messages ("Add police patrol route")
5. Push before you stop for the day
6. Open a pull request into develop when the task is done
7. After merge: pull develop, delete your local branch, unlock your files

Need something that was just merged into develop while you're in the middle of a task?
Commit your work first, then bring develop into your branch:
`git pull origin develop` (GitHub Desktop: Branch > Update from develop)

## Scenes and prefabs
- Every person has a sandbox: Assets/_Project/Scenes/Sandbox/Sandbox_<Name>.unity
  Only edit your own sandbox. Sandboxes are not part of the build.
- MainMenu and Level01 are shared. Lock before editing, unlock after your PR is merged:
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
     Change it to `documentation` if the task is docs only
   - **Milestone**: the current milestone, so we see the progress towards it

Keep tasks small: about 1-3 days of work. Split bigger features into several issues.

### Working on the issue
1. Create the branch, named after the issue number:
```
git switch develop
git pull
git switch -c feature/5-police-patrol
git push -u origin feature/5-police-patrol
```
   - Bugs use fix/ instead: fix/7-player-falls-through-floor
   - Lowercase, words joined with hyphens, no spaces
2. Optional: on the issue page, under **Development**, link your branch
3. Mention the issue in commit messages if you like: "Add patrol waypoints #5"
4. Tick the task checkboxes in the issue as you finish them
5. Questions about the task go as comments on the issue

### Closing the issue
- Write `Closes #5` in your pull request description
- When the pull request is merged into develop, the issue closes by itself and the milestone progress updates
- Don't close issues by hand unless the task was cancelled (then add a comment why)

### Found a bug but can't fix it now?
Create an issue with the **🐞 Bug report** template. It asks what happened, the steps to reproduce,
and what should have happened, and adds the `bug` label for you.

## Pull requests, reviews and merging
**No pull request is merged without a review.**

1. **Before opening**: make sure Unity's Console has no red errors, and that the Files changed list
   only contains what your task needs (with all .meta files)
2. **Open the pull request** into develop. The description is pre-filled from our PR template:
   fill it in, write the issue number after `Closes #`, and tick the checklist.
   Not finished yet? Open it as a **Draft pull request** and click **Ready for review** when it is
3. **Post the link in the group chat** and ask for a review. Anyone in the team can review.
   GitHub also automatically asks the code owners of the files you changed (see Code owners below)
4. **The reviewer** checks the changes (Files changed tab), then chooses **Review changes**:
   - **Approve**: looks good
   - **Request changes**: something must be fixed first. Say clearly what
5. If changes were requested: fix them on the same branch, commit and push. The pull request updates
   by itself. Then click **Re-request review**
6. **When approved, the reviewer merges it**: Squash and merge, check the commit message, Confirm.
   The branch is deleted automatically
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
Their approval is not required: anyone in the team can still review and merge, as above.
It just makes sure the person who knows that part of the game sees the change.

| Area | Owner |
|---|---|
| Vehicles | @NiemiJimi |
| Interaction, inventory, audio | @JuliaVovenko |
| NPC | @ialko007 |
| Contracts, HEAT | @jelmiz1 |
| Player movement | @Alrop |
| UI | @KonstaKK |
| Weather, time of day | @RoniS02 |
| Everything else: Core, project settings, packages, `.github/`, this file | @NiemiJimi |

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
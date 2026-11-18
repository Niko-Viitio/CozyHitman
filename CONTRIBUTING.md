# Contributing to CozyHitman

## Setup (once per PC)
- Install Unity **6000.3.8f1** exactly. Paste this in your browser: unityhub://6000.3.8f1/1c7db571dde0
- Install Git for Windows (includes Git LFS, needed for locking) and GitHub Desktop
- In Git Bash, run once: git lfs install
- Make Git open Notepad instead of Vim: git config --global core.editor notepad
- GitHub: Settings > Emails > tick "Keep my email addresses private"
- Clone to a short path without special letters or spaces, NOT inside Documents, Desktop or OneDrive
  (for example C:\Projects\CozyHitman)
- After cloning, switch to the develop branch

## Branches
- main: released builds only. Never commit directly.
- develop: the team's working version. Never commit directly.
- feature/<issue>-<name>: one branch per task, made from develop (e.g. feature/12-police-ai)
- fix/<issue>-<name>: bug fixes, made from develop
- release/x.y.z and hotfix/x.y.z: handled by Jimi

## Daily routine
1. Switch to develop and pull
2. Create or switch to your task branch
3. Lock shared scenes before editing them (see below)
4. Commit small and often, with clear messages ("Add police patrol route")
5. Push before you stop for the day
6. Open a pull request into develop when the task is done
7. After merge: pull develop, delete your local branch, unlock your files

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
- When you add the first real file to a folder, delete its .gitkeep
- In GitHub Desktop: Repository > Open in Git Bash to run the lock commands (first set File > Options > Integrations > Shell to Git Bash)

## Assets and repository size (no Git LFS storage)
- Commit only exported assets (.fbx, .png). Keep source files (.blend, .psd) on the shared drive
- Use compressed audio (.ogg), not .wav
- No single file over 50 MB. Ask Jimi first
- Try Asset Store packs in a separate test project first. Import only what you use, into Assets/Plugins

## Unity rules
- Save in Unity before switching branches, pulling or discarding
- Always commit .meta files together with their assets
- Never commit Library/, Temp/, Logs/, UserSettings/
- Check the Changes list before every commit: Unity changes files on its own
- If a script shows as missing after a pull: do NOT save, ask Jimi
- Never hand-merge scenes or prefabs: keep one side and redo your change

## Pull requests
- Into develop, using Squash and merge
- Write "Closes #<issue number>" in the description
- Check the commit message before confirming the merge
- Delete the branch after merging

## Issues, milestones and branches
Every programming task starts as a GitHub issue. The issue number then follows the work all the way:
issue #5 → branch feature/5-... → pull request "Closes #5" → the issue closes automatically.

### 1. Create the issue (before you start working)
1. Repo → Issues → New issue
2. Title: short and clear, e.g. "Police patrol AI"
3. Description, for example:

```
## Goal
What this task adds and why.

## Tasks
- [ ] First step
- [ ] Second step

## Done when
How we know it works (e.g. "police walk their route in my sandbox").
```

4. Right sidebar:
   - Assignees: yourself
   - Labels: enhancement (new feature) or bug (something broken)
   - Milestone: the current milestone
5. Create it, and note the number (e.g. #5)

- Check the existing issues first, so nobody does the same task twice
- Keep tasks small: about 1-3 days of work. Split bigger features into several issues

### 2. Create the branch, named after the issue
```
git switch develop
git pull
git switch -c feature/5-police-patrol
git push -u origin feature/5-police-patrol
```
- Bugs use fix/ instead: fix/7-player-falls-through-floor
- Lowercase, words joined with hyphens, no spaces
- Optional: on the issue page, under Development, link your branch

### 3. While working
- Mention the issue in commit messages if you like: "Add patrol waypoints #5"
- Tick the task checkboxes in the issue as you finish them
- Questions about the task go as comments on the issue

### 4. Finish with a pull request
- Pull request into develop, with "Closes #5" in the description
- After the merge, the issue closes by itself and the milestone progress updates

### Don't forget the documentation!
If your task has introduced some not yet acknowledged features or techical details (such as classes, methods, properties) that
**other developers should be aware about to work with**, it is worth creating a techincal document for it within `/Docs` directory.

It's the best to save your documentation in some mutable text format, such as `.txt` or `.md`,
so if there are gonna be any changes, it will be easy & quick to update your documentation.

### Found a bug but can't fix it now?
Create an issue with the bug label: what happened, steps to reproduce, and what should have happened.

## Help
Ask Jimi before force-unlocking a file, deleting someone else's branch, or if Git does something unexpected.
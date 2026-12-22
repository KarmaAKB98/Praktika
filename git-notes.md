# Git notes

## Task 35 — GitHub workflow

### Commands

- `git switch -c feature/task-35`
- `git add .gitignore .editorconfig`
- `git commit -m "chore: add gitignore and editorconfig"`
- `git push -u origin feature/task-35`
- `gh pr create --base main --head feature/task-35`
- `gh pr merge feature/task-35 --merge`

### Pull request

PR link will be recorded after creation.

### What I learned

The formatting and ignore configuration were added in their own commit. The task branch uses small Conventional Commits and is merged through a pull request.

## Task 35 — rebase demo

- First small change: start the rebase exercise.
- Second small change: record the interactive rebase command.
- Third small change: record the squash result.

### Pull request

https://github.com/KarmaAKB98/Praktika/pull/1 — merged into main.

### Rebase result

Three commits were combined with git rebase -i HEAD~3 using squash. The output of git log --oneline after the rebase:

``text
b1d6201 docs: task 35 - start rebase notes
3e3e196 Merge pull request #1 from KarmaAKB98/feature/task-35
1a40a37 chore: task 35 - refine gitignore patterns
e79deeb docs: task 35 - add workflow notes
ac3243f feat: task 35 - include pull request commands
d257ac0 chore: add gitignore and editorconfig
ff68f62 refactor: register level two and update documentation
5b5e4e4 feat: task 35 - add git workflow guide
cb4a043 feat: task 34 - group words with linq
d992cb9 feat: task 33 - query employee data
da8c9d4 feat: task 32 - validate temperature
94a337a feat: task 31 - dispose file writer
0024cb9 feat: task 30 - add bank account exception
bf3c6c4 feat: task 29 - add notification factory
dacbec7 feat: task 28 - compare points by value
9514fe7 feat: task 27 - sort students
c276235 feat: task 26 - add discount strategies
85fb051 feat: task 25 - add sortable shapes
f2c6dd0 feat: task 24 - add animal hierarchy
6b86688 feat: task 23 - demonstrate nullable values
b97c405 feat: task 21 - add weekday enum
570df70 feat: task 20 - add generic methods
bfef5da feat: task 19 - implement stack and queue
cfd2ae0 feat: task 18 - compare integer parsing
8de3f36 feat: task 17 - compare string building
03dfe1d feat: task 16 - add string extensions
52f96ed Add files via upload
035b72f chore: sync current practicum files
64cd8b1 docs: update practicum README
bda84f9 docs: task 15 - record git history and notes
899bca4 fix: task 15 - resolve readme merge conflict
70c0a22 docs: task 15 - change readme in main
30ec004 docs: task 15 - change readme in feature
d2b4350 merge: task 15 - merge git basics feature
ed78830 docs: task 15 - add git basics exercise
9472bfe chore: task 00 - initialize practicum project
``

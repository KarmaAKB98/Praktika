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

# Git notes

## Task 15 — Basic git

### Commands

- git init -b main
- git switch -c feature/git-basics
- git merge --no-ff feature/git-basics
- git switch -c feature/conflict
- git merge feature/conflict
- git log --graph --oneline --all

### Output (git log --graph --oneline --all)

``text
*   899bca4 fix: task 15 - resolve readme merge conflict
|\  
| * 30ec004 docs: task 15 - change readme in feature
* | 70c0a22 docs: task 15 - change readme in main
|/  
*   d2b4350 merge: task 15 - merge git basics feature
|\  
| * ed78830 docs: task 15 - add git basics exercise
|/  
* 9472bfe chore: task 00 - initialize practicum project
``

### What I learned

Выполнены коммиты с Conventional Commits, создана feature-ветка и выполнено слияние. Конфликт одной строки README.md был создан в двух ветках, разрешён вручную; конфликтные маркеры удалены.
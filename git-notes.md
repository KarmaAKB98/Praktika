# Заметки по Git

## Задание 35 — Pull Request

### Команды

- `git switch -c feature/task-35`
- `git add .gitignore .editorconfig`
- `git commit -m "chore: add gitignore and editorconfig"`
- `git push -u origin feature/task-35`
- `gh pr create --base main --head feature/task-35`
- `gh pr merge feature/task-35 --merge`

### Pull Request

[PR #1 — изменения задания 35](https://github.com/KarmaAKB98/Praktika/pull/1). Слит в `main`.

### Что я понял

`.gitignore` и `.editorconfig` добавлены отдельным коммитом. Для задания создана ветка `feature/task-35`, изменения отправлены на GitHub и прошли через Pull Request в `main`.

## Задание 35 — интерактивный rebase

Для проверки rebase сделал три небольших коммита в `git-notes.md`:

- начал заметки по rebase;
- записал команду интерактивного rebase;
- отметил результат объединения коммитов.

### Результат

Три коммита объединены командой `git rebase -i HEAD~3` с помощью `squash`
`git log --oneline`:

```text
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
```

### Что я понял

Интерактивный rebase позволяет объединить несколько локальных коммитов в один. После rebase итог проверил через `git log --oneline`.

## Задание 46 — git stash

До сохранения: список пуст (команда git stash list не вывела записей).

После git stash push:

``text
stash@{0}: On feature/stash-demo: task 46 temporary changes
``

После git stash pop список снова пуст:

``text

``

Команды: git stash push -m "task 46 temporary changes", git stash list, переключение на main и обратно в eature/stash-demo, затем git stash pop. Незакоммиченная строка восстановлена.
## Задание 47 — интерактивный squash

### До rebase (git log --oneline -4)

``text
4edef7e docs: task 47 - finish squash demo
11c7d36 docs: task 47 - add third step
ee02a92 docs: task 47 - add second step
6709f4b docs: task 47 - create squash demo
``

Выполнено git rebase -i HEAD~4; первый коммит оставлен, следующие три объединены через squash.

### После rebase (git log --oneline -4)

``text
1879c65 docs: task 47 - create squash demo
54582eb merge: task 46 - merge stash demo
70936c9 docs: task 46 - record stash workflow
fea6efc docs: task 46 - prepare stash demo
``
## Задание 48 — тег v1.0.0

### git tag

``text
v1.0.0
``

### git show v1.0.0 (аннотация и целевой коммит)

``text
tag v1.0.0
Tagger:     KarmaAKB98 <KarmaAKB98@users.noreply.github.com>
TaggerDate: Tue Dec 22 13:03:48 2026 +0300

Release v1.0.0

commit 430a400c1383cf4bae5b53def8f5e8fa5f19152e
Merge: 54582eb fd419ba
Author:     KarmaAKB98 <KarmaAKB98@users.noreply.github.com>
AuthorDate: Tue Dec 22 13:03:33 2026 +0300
Commit:     KarmaAKB98 <KarmaAKB98@users.noreply.github.com>
CommitDate: Tue Dec 22 13:03:33 2026 +0300

    merge: task 47 - merge squashed demo
``
## Задание 49 — восстановление через reflog

Для проверки создан коммит $lost, затем в изолированной ветке выполнено git reset --hard HEAD~1. Коммит восстановлен командой git reset --hard 7051274c37b253581175b23be899999edd5fc116.

### git reflog после reset

``text
efe0135 HEAD@{0}: reset: moving to HEAD~1
7051274 HEAD@{1}: commit: docs: task 49 - create recoverable commit
efe0135 HEAD@{2}: checkout: moving from main to feature/reflog-demo
efe0135 HEAD@{3}: commit: docs: task 48 - record release tag
430a400 HEAD@{4}: merge feature/squash-demo: Merge made by the 'ort' strategy.
``

### git reflog после восстановления

``text
7051274 HEAD@{0}: reset: moving to 7051274c37b253581175b23be899999edd5fc116
efe0135 HEAD@{1}: reset: moving to HEAD~1
7051274 HEAD@{2}: commit: docs: task 49 - create recoverable commit
efe0135 HEAD@{3}: checkout: moving from main to feature/reflog-demo
efe0135 HEAD@{4}: commit: docs: task 48 - record release tag
``

### git log --oneline

``text
7051274 docs: task 49 - create recoverable commit
efe0135 docs: task 48 - record release tag
430a400 merge: task 47 - merge squashed demo
fd419ba docs: task 47 - create squash demo
54582eb merge: task 46 - merge stash demo
``
## Задание 50 — поиск ошибки через bisect

В отдельной ветке создана история из десяти коммитов. В шаге 5 проверка чётности намеренно изменена на неверную; после поиска она исправлена отдельным коммитом.

### Результат git bisect

``text
Bisecting: 1 revision left to test after this (roughly 1 step)
[d125df7a311e0c3f21ad894305c8964ffe09b3d6] chore: task 50 - bisect history step 3
``

### Журнал bisect

``text
git bisect start
# status: waiting for both 'good' and 'bad' commits
# bad: [5c39bf9f66d2868816d841847f343e6441826d95] chore: task 50 - bisect history step 10
git bisect bad 5c39bf9f66d2868816d841847f343e6441826d95
# status: waiting for 'good' commit(s), 'bad' commit known
# good: [962a92edf65e6b4c360ce2b510765d60f76e3396] feat: task 50 - add correct bisect sample
git bisect good 962a92edf65e6b4c360ce2b510765d60f76e3396
# bad: [0a979d76daa0a81047096e84b8dc492808bccd5a] chore: task 50 - bisect history step 5
git bisect bad 0a979d76daa0a81047096e84b8dc492808bccd5a
``

После поиска выполнено git bisect reset, чтобы вернуть рабочую ветку к её вершине.
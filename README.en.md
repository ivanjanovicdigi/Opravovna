# Opravovňa (Repair shop)

Slovenská verzia: [README.md](README.md)

Twenty small C# programs. Each one is broken or unfinished. Your job: fix them on
**your own branch** and send them to GitHub or GitLab (Push).

Each task is a separate project in the solution `Opravovna.sln`. The task folder contains
`Program.cs` and the task sheet in Slovak (`ZADANIE.md`) and in English (`TASK.md`).
Both have the same content; choose your language. The programs themselves print Slovak
text, and the expected output is always given exactly.

## Tasks

| #  | Task | Level | Difficulty | Sheet |
|----|------|-------|------------|-------|
| 01 | Pozdrav (Greeting) | Compilation | ⭐ | [EN](Uloha01_Pozdrav/TASK.md) · [SK](Uloha01_Pozdrav/ZADANIE.md) |
| 02 | Kino (Cinema) | Compilation | ⭐ | [EN](Uloha02_Kino/TASK.md) · [SK](Uloha02_Kino/ZADANIE.md) |
| 03 | Záhrada (Garden) | Compilation | ⭐⭐ | [EN](Uloha03_Zahrada/TASK.md) · [SK](Uloha03_Zahrada/ZADANIE.md) |
| 04 | Zvieratá (Animals) | Compilation | ⭐⭐ | [EN](Uloha04_Zvierata/TASK.md) · [SK](Uloha04_Zvierata/ZADANIE.md) |
| 05 | Klub (Club) | Compilation | ⭐⭐ | [EN](Uloha05_Klub/TASK.md) · [SK](Uloha05_Klub/ZADANIE.md) |
| 06 | Priemer (Average grade) | Debugging | ⭐⭐ | [EN](Uloha06_Priemer/TASK.md) · [SK](Uloha06_Priemer/ZADANIE.md) |
| 07 | Teplomer (Thermometer) | Debugging | ⭐⭐ | [EN](Uloha07_Teplomer/TASK.md) · [SK](Uloha07_Teplomer/ZADANIE.md) |
| 08 | Vstupné (Admission) | Debugging | ⭐⭐ | [EN](Uloha08_Vstupne/TASK.md) · [SK](Uloha08_Vstupne/ZADANIE.md) |
| 09 | Heslo (Strong password) | Debugging | ⭐⭐⭐ | [EN](Uloha09_Heslo/TASK.md) · [SK](Uloha09_Heslo/ZADANIE.md) |
| 10 | Sporenie (Savings) | Debugging | ⭐⭐ | [EN](Uloha10_Sporenie/TASK.md) · [SK](Uloha10_Sporenie/ZADANIE.md) |
| 11 | Chladnička (Fridge) | Debugging | ⭐⭐⭐ | [EN](Uloha11_Chladnicka/TASK.md) · [SK](Uloha11_Chladnicka/ZADANIE.md) |
| 12 | Krúžok (Club group) | Debugging | ⭐⭐⭐ | [EN](Uloha12_Kruzok/TASK.md) · [SK](Uloha12_Kruzok/ZADANIE.md) |
| 13 | Nákup (Shopping cart) | Debugging | ⭐⭐⭐ | [EN](Uloha13_Nakup/TASK.md) · [SK](Uloha13_Nakup/ZADANIE.md) |
| 14 | Playlist | Completion | ⭐⭐ | [EN](Uloha14_Playlist/TASK.md) · [SK](Uloha14_Playlist/ZADANIE.md) |
| 15 | Peňaženka (Wallet) | Completion | ⭐⭐⭐ | [EN](Uloha15_Penazenka/TASK.md) · [SK](Uloha15_Penazenka/ZADANIE.md) |
| 16 | Hádaj číslo (Guess the number) | Completion | ⭐⭐ | [EN](Uloha16_HadajCislo/TASK.md) · [SK](Uloha16_HadajCislo/ZADANIE.md) |
| 17 | Parkovisko (Car park) | Completion | ⭐⭐⭐ | [EN](Uloha17_Parkovisko/TASK.md) · [SK](Uloha17_Parkovisko/ZADANIE.md) |
| 18 | Vysvedčenie (School report) | Structure | ⭐⭐ | [EN](Uloha18_Vysvedcenie/TASK.md) · [SK](Uloha18_Vysvedcenie/ZADANIE.md) |
| 19 | Hrdina (Hero) | Structure | ⭐⭐ | [EN](Uloha19_Hrdina/TASK.md) · [SK](Uloha19_Hrdina/ZADANIE.md) |
| 20 | Turnaj (Tournament) | Structure | ⭐⭐⭐ | [EN](Uloha20_Turnaj/TASK.md) · [SK](Uloha20_Turnaj/ZADANIE.md) |

Go in order. If you are stuck on a task for more than 10 minutes, open the hints or ask
the teacher.

### Levels

- **Compilation:** the program cannot run. Rider underlines the errors with a red squiggle
  and, when you run it, lists the errors with the file and line number.
- **Debugging:** the program runs, but calculates wrongly, crashes or gets stuck.
  You find the mistake with a breakpoint and stepping (see below).
- **Completion:** parts of the code are missing. You find them by the comment `TODO`.
- **Structure:** the program is badly written. Rewrite it as the task says, so that the
  output matches exactly.

### What a task sheet looks like

Every task sheet has three parts:

1. **Task:** which output the program must print. Start here.
2. **Hints:** how many mistakes there are and how to find them. Hidden, open it with a click.
3. **Solution:** all the fixes. Also hidden; open it only after your own attempt.

In Rider, switch `TASK.md` (or `ZADANIE.md`) to the Preview view, so that the hints and
the solution stay hidden.

## Where the repository is

The repository exists twice, with the same content. Use the one where you have an account:

- **GitHub:** https://github.com/ivanjanovicdigi/Opravovna
- **GitLab:** https://gitlab.com/ivan.janovic/opravovna

## Once at the start

1. **Account:** send the teacher your username on GitHub or on GitLab.
2. **Access:**
   - GitHub: you get an invitation (by e-mail or as a notification on GitHub). Accept it.
     Until you accept it, Push does not work.
   - GitLab: the teacher adds you to the project and you get an e-mail. Nothing else is needed.
3. **Clone:** on the welcome screen of Rider click Clone Repository, paste the address of
   the repository from your platform and confirm Clone. The solution `Opravovna.sln` opens.
4. **Your own branch:** at the top of Rider click the name of the active branch (branch
   `main`) → New Branch → type the branch name → Create.
   - Ró: `ro-name-surname`, for example `ro-jana-novakova`
   - Lambda: `lambda-name-surname`, for example `lambda-peter-horvath`
   - Lowercase letters only, no diacritics, words separated by a hyphen.
5. Check that the active branch is now yours, not branch `main`.

## For every task

1. In the Solution window open the task folder, read the task sheet and open `Program.cs`.
2. At the top, next to the Run button, choose the task's project in the list, for example
   `Uloha06_Priemer`, and run it.
3. Fix the code. Run it until the output **exactly** matches the example in the task
   sheet: spaces, full stops, capital letters and diacritics.
4. **Commit:** in the Commit window tick only the files of this task, type the message from
   the task sheet (for example `Task 06: fix average`) and confirm Commit.
5. **Push:** Git → Push. The first Push also creates your branch on GitHub or GitLab.

Make one commit and Push after every task. That way the teacher sees how you are progressing.

## A task through a request

When the teacher asks for it, you don't send a task straight to your branch, but through
a request (GitLab: merge request, GitHub: pull request). A classmate from your pair reviews
and merges it. The pair must be on the same platform (both GitHub or both GitLab).

The target branch of the request is **your branch** (`lambda-name-surname` or
`ro-name-surname`), not branch `main`. Branch `main` belongs to the teacher and is protected.

1. **Update your branch:** the active branch is your branch; Pull.
2. **Task branch:** New Branch → `ulohaNN-name-surname` (*úloha* = task), for example
   `uloha01-peter-horvath`. It starts from your branch.
3. **Fix:** fix and run the task as for every task (steps 1 to 3 above).
4. **Commit and Push** with the message from the task sheet. The first Push also creates
   the task branch on the web.
5. **Request on the web:**
   - GitHub: Pull requests → New pull request. On the left (base) choose your branch,
     on the right (compare) the task branch.
   - GitLab: Merge requests → New merge request. Source branch is the task branch,
     target branch is your branch.
   - Careful: the web suggests target branch `main` by default. Change it to your branch.
   - Title: the message from the task sheet. Reviewer: the classmate from your pair.
6. **Review (done by the classmate):** on the Files changed tab (GitHub) or Changes tab
   (GitLab) they write at least one specific comment on a line, then Approve and Merge.
   After the Merge they delete the task branch (GitHub: Delete branch, GitLab: Delete
   source branch).
7. **Fix after a comment:** if the classmate finds something, fix it on the same task
   branch, Commit and Push. The request updates by itself; you don't need a new request.
8. **After the Merge:** Checkout your branch and Pull. The next task starts with step 1.

On GitHub you cannot approve your own pull request. A classmate always approves it.

## Rules

- **Recommendation:** solve the tasks without AI (ChatGPT, Copilot, AI Assistant in Rider).
  The goal is to learn to find and fix errors yourself. When you are stuck, open the hints
  first, and the solution only after that.
- Work only on your own branch and on your task branches (`ulohaNN-name-surname`).
  Do not push anything to your classmates' branches. The only exception: as a reviewer,
  you merge a classmate's approved request into their branch on the web.
- You cannot push to branch `main`. GitHub and GitLab both protect it and reject the Push.
- Do not change the files `ZADANIE.md` and `TASK.md`. Where the task says so, do not change
  the function `Main` either.
- Until you fix all the tasks, Rider will report errors in the other projects. That is fine:
  always run only the project of the task you are working on. If Rider warns you about errors
  before a commit, you can choose Commit Anyway, but only if the task you are committing works.
- The teacher checks the branches with a program that runs every task and compares the
  output with the task sheet. Then the teacher also looks at the code itself.

### I committed to branch main by mistake

Push fails, because branch `main` is protected. Create your own branch now (New Branch).
The new branch starts from the current state, so your commit will be on it. Then Push.

## Debugging in Rider

- **Breakpoint:** click next to the line number. A red dot appears.
- **Debug:** start the program with the Debug button (next to Run). The program stops at
  the breakpoint and the Debug window shows the values of the variables.
- **Step Over:** runs the program one line further. Watch how the values change.
- **Stop:** the red square stops a program that got stuck.
- A simpler way: temporarily add a `Console.WriteLine` with the value of a variable.
  Delete it before the commit.

## Running

You need Rider with the .NET SDK. The projects target .NET 8, but they also run on newer .NET.

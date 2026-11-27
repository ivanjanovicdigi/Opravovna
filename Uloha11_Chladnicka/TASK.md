# Task 11 · Chladnička (Fridge)

**Level:** Debugging · ⭐⭐⭐ · about 15 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The class `Chladnicka` (fridge) keeps a list of foods. It can print them and throw away
those that are past their use-by date (fewer than 0 days left). The program does not work
correctly. Your goal is to fix it so that it prints exactly this output:

```text
V chladničke:
- mlieko (dni do spotreby: 2)
- jogurt (dni do spotreby: -1)
- syr (dni do spotreby: -3)
- šunka (dni do spotreby: 4)
- vajcia (dni do spotreby: -2)
- maslo (dni do spotreby: 10)
Vyhodené potraviny: 3
Po upratovaní:
- mlieko (dni do spotreby: 2)
- šunka (dni do spotreby: 4)
- maslo (dni do spotreby: 10)
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
When the output matches, commit `Task 11: fix fridge` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **2 mistakes** in the class `Chladnicka`, each in a different function.
- One is simple and you will see it in the very first printout. The other is tricky:
  only two foods are thrown away and one expired food stays in the fridge.
- What to look at:
  - Which index does a list start at?
  - Put a breakpoint in the function `VyhodPoZaruke` and step through it. Watch `i` and the
    content of the list `Potraviny`. What happens to `syr` when `jogurt`, which is in front
    of it, is removed?
  - Read the comment at `RemoveAt`: where do the items after the removed item move?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 23 | the printout starts at index 1, so the first food is not printed | `for (int i = 0; i < Potraviny.Count; i++)` |
| 35 | after `RemoveAt(i)` the next food moves to index `i`, but the loop continues with `i + 1`, so it skips it | go through the list backwards: `for (int i = Potraviny.Count - 1; i >= 0; i--)` |

Another correct option: keep the loop going forwards and add `i--;` right after
`RemoveAt(i);`. The index goes one step back and the loop checks the food that moved.

Why: when you remove an item from a list, all items after it move one place forward.
A loop that goes forwards then skips the item right after the removed one. When the loop
goes backwards, only the items it has already checked move.

</details>

# Task 13 · Nákup (Shopping cart)

**Level:** Debugging · ⭐⭐⭐ · about 15 minutes

Slovenská verzia: [ZADANIE.md](ZADANIE.md)

## 1 · Task

The class `Kosik` (cart) keeps a list of shopping items. It can print them, add up the
price and find out whether something is in the cart. The program does not work correctly.
Your goal is to fix it so that it prints exactly this output:

```text
1 x pizza po 8 € = 8 €
3 x kofola po 2 € = 6 €
4 x zmrzlina po 1 € = 4 €
Spolu: 18 €
Je v košíku kofola? áno
Je v košíku bageta? nie
```

The output must match exactly: spaces, full stops, capital letters and diacritics.
The program prints Slovak text; keep it as it is. **Do not change the function `Main`.**
When the output matches, commit `Task 13: fix cart` and push.

> **Recommendation:** solve the task without AI (ChatGPT, Copilot, AI Assistant in Rider).
> The goal is to learn to find and fix errors yourself.

Try it yourself first. The hints and the solution are below, hidden.

---

## 2 · Hints

<details>
<summary>Open if you are stuck</summary>

- There are **3 mistakes** in the class `Kosik`. The class `Polozka` (item) is correct.
- First the program crashes with `NullReferenceException`. It means the program tried to
  use an object that has not been created yet.
- Also look at the yellow warnings Rider shows when it builds the program. Two of them
  point right at the mistakes.
- What to look at:
  - A list is an object too. Where in the class `Kosik` is it created with `new`?
  - In the function `Spolu`, watch the variable `sucet` with a breakpoint: is it added to,
    or overwritten?
  - `return` ends the function immediately, even if the loop has not gone through all items.
    When do we really know that an item is not in the cart?

</details>

---

## 3 · Solution

<details>
<summary>Open only after your own attempt</summary>

| Line | Error | Correct |
|------|-------|---------|
| 22 | the list `Polozky` is never created, adding an item crashes | `public List<Polozka> Polozky = new List<Polozka>();` |
| 50 | the sum is overwritten with the price of the last item at every step | `sucet = sucet + cena;` |
| 65 to 68 | the `else` branch with `return false` ends the search at the first item | delete the whole `else` branch, `return false;` after the loop is enough |

Why: a variable of a list type is only a place for a list. The list itself is created only
with `new`. When adding up, add to the sum so far; do not replace it. We know that an item
is not in the cart only after the loop has gone through all items, so `return false`
belongs after the loop.

</details>

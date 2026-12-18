document.querySelectorAll("[data-rating-form]").forEach((form) => {
  const hint = form.querySelector("[data-rating-hint]");
  const ratingLabels = {
    1: "Needs improvement",
    2: "Could be better",
    3: "A good experience",
    4: "A lovely experience",
    5: "Lovely experience"
  };

  form.querySelectorAll('input[name="Rating"]').forEach((input) => {
    input.addEventListener("change", () => {
      hint.textContent = ratingLabels[input.value];
    });
  });
});

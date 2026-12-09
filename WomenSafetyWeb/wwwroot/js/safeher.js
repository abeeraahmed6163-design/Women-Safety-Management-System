document.querySelectorAll("[data-request-card]").forEach((card, index) => {
  const status = card.querySelector("[data-status]");
  const actions = card.querySelector("[data-actions]");
  const progressNote = card.querySelector("[data-progress-note]");

  const setStage = (stage) => {
    const labels = {
      accepted: ["Accepted by you", "status-accepted"],
      progress: ["In progress", "status-progress"],
      complete: ["Completed", "status-complete"]
    };

    status.textContent = labels[stage][0];
    status.className = `request-status ${labels[stage][1]}`;
  };

  const showActions = (stage) => {
    actions.innerHTML = `
      <span class="trusted-note"><span aria-hidden="true">♡</span> You’re making a difference</span>
      <div class="action-group">
        ${stage !== "complete" ? '<button class="button button-soft button-small" type="button" data-action="update">Update progress</button>' : ""}
        ${stage !== "complete" ? '<button class="button button-primary button-small" type="button" data-action="complete">Mark complete</button>' : ""}
      </div>
    `;

    if (stage === "complete") {
      actions.querySelector(".trusted-note").textContent = "♡ Thank you for being there";
    }
  };

  card.addEventListener("click", (event) => {
    const button = event.target.closest("[data-action]");
    if (!button) return;

    if (button.dataset.action === "accept") {
      setStage("accepted");
      showActions("accepted");
      const availableCount = [...document.querySelectorAll("[data-status]")].filter((item) => item.classList.contains("status-open")).length;
      document.querySelectorAll("[data-request-count]").forEach((item) => {
        item.textContent = availableCount;
      });
      return;
    }

    if (button.dataset.action === "update") {
      if (card.querySelector(".progress-editor")) return;
      const editor = document.createElement("div");
      editor.className = "progress-editor";
      editor.innerHTML = `
        <label for="progress-${index}">Share a quick progress update</label>
        <textarea id="progress-${index}" maxlength="240" placeholder="A short update for the seeker..."></textarea>
        <button class="button button-soft button-small" type="button" data-action="save-update">Save update</button>
      `;
      card.append(editor);
      editor.querySelector("textarea").focus();
      return;
    }

    if (button.dataset.action === "save-update") {
      const editor = card.querySelector(".progress-editor");
      const update = editor.querySelector("textarea").value.trim();
      if (!update) {
        editor.querySelector("textarea").focus();
        return;
      }

      progressNote.textContent = `Progress update: ${update}`;
      progressNote.hidden = false;
      editor.remove();
      setStage("progress");
      showActions("progress");
      return;
    }

    if (button.dataset.action === "complete") {
      const editor = card.querySelector(".progress-editor");
      if (editor) editor.remove();
      setStage("complete");
      showActions("complete");
    }
  });
});

const ratingForm = document.querySelector("[data-rating-form]");
if (ratingForm) {
  const hint = document.querySelector("[data-rating-hint]");
  const ratingLabels = {
    1: "Needs improvement",
    2: "Could be better",
    3: "A good experience",
    4: "A lovely experience",
    5: "Lovely experience"
  };

  ratingForm.querySelectorAll('input[name="rating"]').forEach((input) => {
    input.addEventListener("change", () => {
      hint.textContent = ratingLabels[input.value];
    });
  });

  ratingForm.addEventListener("submit", (event) => {
    event.preventDefault();
    document.querySelector("[data-rating-success]").hidden = false;
  });
}

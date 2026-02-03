(function () {
    let sort = "dateDesc";
    let isAuthed = false;

    async function fetchMe() {
        const res = await fetch("/api/comments/me");
        return await res.json();
    }

    async function loadComments() {
        const res = await fetch(`/api/comments?sort=${encodeURIComponent(sort)}`);
        const items = await res.json();

        const list = $("#commentsList");
        list.empty();

        items.forEach(c => {
            const created = new Date(c.createdAtUtc).toLocaleString();
            const updated = c.updatedAtUtc ? (" • edited " + new Date(c.updatedAtUtc).toLocaleString()) : "";

            const row = $(`
        <div class="comment" data-id="${c.id}">
          <div>
            <div><b>${escapeHtml(c.userName)}</b> <span style="opacity:.7;">${created}${updated}</span></div>
            <div class="comment-text" style="margin-top:6px;">${escapeHtml(c.text)}</div>
          </div>
          <div class="comment-actions" style="display:flex; gap:8px;"></div>
        </div>
      `);

            if (c.isMine === true) {
                row.find(".comment-actions").append(`
             <button class="navigation btn-edit" type="button">Edit</button>
             <button class="navigation btn-del" type="button">Delete</button>
            `);
            }


            list.append(row);
        });
    }

    async function createComment(text) {
        const res = await fetch("/api/comments", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ text })
        });

        if (res.status === 401) {
            alert("Please login to comment.");
            return;
        }
        if (!res.ok) {
            const msg = await res.text();
            alert("Error: " + msg);
            return;
        }
    }

    async function updateComment(id, text) {
        const res = await fetch(`/api/comments/${id}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ text })
        });

        if (res.status === 403) { alert("You can edit only your own comments."); return; }
        if (!res.ok) { alert("Update failed."); return; }
    }

    async function deleteComment(id) {
        const res = await fetch(`/api/comments/${id}`, { method: "DELETE" });

        if (res.status === 403) { alert("You can delete only your own comments."); return; }
        if (!res.ok) { alert("Delete failed."); return; }
    }

    function escapeHtml(s) {
        return String(s)
            .replaceAll("&", "&amp;")
            .replaceAll("<", "&lt;")
            .replaceAll(">", "&gt;")
            .replaceAll('"', "&quot;")
            .replaceAll("'", "&#039;");
    }

    $(async function () {
        const me = await fetchMe();
        isAuthed = me.isAuthenticated === true;

        if (!isAuthed) {
            $("#authNotice").html(`Only registered users can comment. <a href="/Account">Go to Account</a>`);
            $("#commentFormWrap").hide();
        } else {
            $("#authNotice").html(`Logged in as <b>${escapeHtml(me.userName)}</b>`);
            $("#commentFormWrap").show();
        }

        await loadComments();

        $("#sortSelect").on("change", async function () {
            sort = $(this).val();
            await loadComments();
        });

        $("#btnSubmit").on("click", async function () {
            const text = $("#commentText").val().trim();
            if (!text) return;
            await createComment(text);
            $("#commentText").val("");
            await loadComments();
        });

        $("#commentsList").on("click", ".btn-del", async function () {
            const id = $(this).closest(".comment").data("id");
            if (!confirm("Delete this comment?")) return;
            await deleteComment(id);
            await loadComments();
        });

        $("#commentsList").on("click", ".btn-edit", async function () {
            const root = $(this).closest(".comment");
            const id = root.data("id");
            const current = root.find(".comment-text").text();
            const next = prompt("Edit comment:", current);
            if (next == null) return;
            const text = next.trim();
            if (!text) return;
            await updateComment(id, text);
            await loadComments();
        });

    });
})();

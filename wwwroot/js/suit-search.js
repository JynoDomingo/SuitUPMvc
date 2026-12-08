const search = document.querySelector("[data-suit-search]");
search?.addEventListener("input", () => {
  const query = search.value.trim().toLocaleLowerCase();
  for (const product of document.querySelectorAll("[data-suit]")) {
    product.hidden = !product.dataset.suit.toLocaleLowerCase().includes(query);
  }
});

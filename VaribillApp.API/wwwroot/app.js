document.addEventListener("DOMContentLoaded", () => {
    // API endpoint definitions
    const API_PRODUCTS = "/api/products";
    const API_TYPES = "/api/producttypes";

    // Local application state
    let state = {
        products: [],
        categories: []
    };

    // DOM Elements
    const productsTableBody = document.getElementById("products-table-body");
    const filterTypeDropdown = document.getElementById("filter-type");
    const searchInput = document.getElementById("search-input");

    // Stats elements
    const statTotalProducts = document.getElementById("stat-total-products");
    const statAvgPrice = document.getElementById("stat-avg-price");
    const statTotalTypes = document.getElementById("stat-total-types");

    // Modal elements
    const productModal = document.getElementById("product-modal");
    const productForm = document.getElementById("product-form");
    const productTypeIdDropdown = document.getElementById("product-type-id");
    const categoryModal = document.getElementById("category-modal");
    const categoryForm = document.getElementById("category-form");
    const categoryList = document.getElementById("category-list");

    // Button Triggers
    const btnAddProduct = document.getElementById("btn-add-product");
    const btnManageTypes = document.getElementById("btn-manage-types");
    const btnCloseProductModal = document.getElementById("btn-close-product-modal");
    const btnCloseCategoryModal = document.getElementById("btn-close-category-modal");
    const btnCancelProduct = document.getElementById("btn-cancel-product");

    /* --- API Integrations (Fetch calls) --- */

    async function fetchAllData() {
        try {
            const [prodRes, typeRes] = await Promise.all([
                fetch(API_PRODUCTS),
                fetch(API_TYPES)
            ]);

            state.products = await prodRes.json();
            state.categories = await typeRes.json();

            updateStats();
            populateCategoryDropdowns();
            renderProductsTable();
        } catch (error) {
            console.error("Error loading application data:", error);
            alert("Error connecting to the backend API.");
        }
    }

    // Refresh only products list
    async function fetchProducts() {
        try {
            const response = await fetch(API_PRODUCTS);
            state.products = await response.json();
            updateStats();
            renderProductsTable();
        } catch (error) {
            console.error("Error fetching products:", error);
        }
    }

    // Refresh only categories list
    async function fetchCategories() {
        try {
            const response = await fetch(API_TYPES);
            state.categories = await response.json();
            updateStats();
            populateCategoryDropdowns();
            renderCategoryList();
        } catch (error) {
            console.error("Error fetching categories:", error);
        }
    }

    /* --- DOM Updates & Rendering --- */

    function updateStats() {
        statTotalProducts.textContent = state.products.length;
        statTotalTypes.textContent = state.categories.length;

        const avg = state.products.length > 0
            ? state.products.reduce((acc, p) => acc + p.price, 0) / state.products.length
            : 0;

        statAvgPrice.textContent = `R${avg.toFixed(2)}`;
    }

    function populateCategoryDropdowns() {
        // Clear old items except default placeholder options
        filterTypeDropdown.innerHTML = '<option value="">All Categories</option>';
        productTypeIdDropdown.innerHTML = '<option value="">Select a Category</option>';

        state.categories.forEach(cat => {
            const opt1 = new Option(cat.name, cat.id);
            const opt2 = new Option(cat.name, cat.id);
            filterTypeDropdown.add(opt1);
            productTypeIdDropdown.add(opt2);
        });
    }

    function renderProductsTable() {
        const searchTerm = searchInput.value.toLowerCase();
        const selectedCategory = filterTypeDropdown.value;

        productsTableBody.innerHTML = "";

        const filtered = state.products.filter(prod => {
            const matchesSearch = prod.name.toLowerCase().includes(searchTerm) ||
                (prod.description && prod.description.toLowerCase().includes(searchTerm));
            const matchesCategory = !selectedCategory || prod.productTypeId == selectedCategory;
            return matchesSearch && matchesCategory;
        });

        if (filtered.length === 0) {
            productsTableBody.innerHTML = `
                <tr>
                    <td colspan="5" style="text-align: center; color: var(--text-secondary); padding: 40px;">
                        <i class="fa-solid fa-box-open" style="font-size: 32px; margin-bottom: 12px; display: block;"></i>
                        No products found matching filters.
                    </td>
                </tr>
            `;
            return;
        }

        filtered.forEach(prod => {
            const tr = document.createElement("tr");
            tr.innerHTML = `
                <td><strong style="color: var(--text-primary);">${prod.name}</strong></td>
                <td><span class="category-tag">${prod.productType ? prod.productType.name : 'Uncategorized'}</span></td>
                <td class="text-right price-text">R${prod.price.toFixed(2)}</td>
                <td style="color: var(--text-secondary); max-width: 300px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">
                    ${prod.description || '-'}
                </td>
                <td>
                    <div class="action-buttons">
                        <button class="btn-icon btn-edit" data-id="${prod.id}"><i class="fa-solid fa-pencil"></i></button>
                        <button class="btn-icon btn-delete" data-id="${prod.id}"><i class="fa-solid fa-trash-can"></i></button>
                    </div>
                </td>
            `;

            // Bind actions dynamically
            tr.querySelector(".btn-edit").addEventListener("click", () => openProductModal(prod.id));
            tr.querySelector(".btn-delete").addEventListener("click", () => deleteProduct(prod.id));

            productsTableBody.appendChild(tr);
        });
    }

    function renderCategoryList() {
        categoryList.innerHTML = "";
        state.categories.forEach(cat => {
            const li = document.createElement("li");
            li.className = "category-item";
            li.innerHTML = `
                <span>${cat.name}</span>
                <button class="btn-icon btn-delete" data-id="${cat.id}"><i class="fa-solid fa-trash"></i></button>
            `;
            li.querySelector(".btn-delete").addEventListener("click", () => deleteCategory(cat.id));
            categoryList.appendChild(li);
        });
    }

    /* --- CRUD Operations --- */

    // Save Product (Create or Update)
    productForm.addEventListener("submit", async (e) => {
        e.preventDefault();

        const id = document.getElementById("product-id").value;
        const payload = {
            id: id ? parseInt(id) : 0,
            name: document.getElementById("product-name").value,
            productTypeId: parseInt(productTypeIdDropdown.value),
            price: parseFloat(document.getElementById("product-price").value),
            description: document.getElementById("product-description").value
        };

        const method = id ? "PUT" : "POST";
        const endpoint = id ? `${API_PRODUCTS}/${id}` : API_PRODUCTS;

        try {
            const response = await fetch(endpoint, {
                method: method,
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload)
            });

            if (response.ok) {
                closeModals();
                await fetchProducts();
            } else {
                const errText = await response.text();
                alert(`Error saving product: ${errText}`);
            }
        } catch (error) {
            console.error("Error saving product:", error);
        }
    });

    // Delete Product
    async function deleteProduct(id) {
        if (!confirm("Are you sure you want to delete this product?")) return;

        try {
            const response = await fetch(`${API_PRODUCTS}/${id}`, { method: "DELETE" });
            if (response.ok) {
                await fetchProducts();
            } else {
                alert("Failed to delete product.");
            }
        } catch (error) {
            console.error("Error deleting product:", error);
        }
    }

    // Add Category
    categoryForm.addEventListener("submit", async (e) => {
        e.preventDefault();
        const inputName = document.getElementById("category-name");

        try {
            const response = await fetch(API_TYPES, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ name: inputName.value })
            });

            if (response.ok) {
                inputName.value = "";
                await fetchCategories();
            } else {
                const errText = await response.text();
                alert(`Error saving category: ${errText}`);
            }
        } catch (error) {
            console.error("Error saving category:", error);
        }
    });

    // Delete Category
    async function deleteCategory(id) {
        if (!confirm("Delete this category? Associated products may block deletion.")) return;

        try {
            const response = await fetch(`${API_TYPES}/${id}`, { method: "DELETE" });
            if (response.ok) {
                await fetchCategories();
            } else {
                const err = await response.text();
                alert(err || "Failed to delete category.");
            }
        } catch (error) {
            console.error("Error deleting category:", error);
        }
    }

    /* --- Modal Controls --- */

    function openProductModal(id = null) {
        productForm.reset();

        if (id) {
            document.getElementById("modal-title").textContent = "Edit Product";
            const prod = state.products.find(p => p.id === id);
            if (prod) {
                document.getElementById("product-id").value = prod.id;
                document.getElementById("product-name").value = prod.name;
                productTypeIdDropdown.value = prod.productTypeId;
                document.getElementById("product-price").value = prod.price;
                document.getElementById("product-description").value = prod.description || "";
            }
        } else {
            document.getElementById("modal-title").textContent = "Add New Product";
            document.getElementById("product-id").value = "";
        }
        productModal.classList.add("show");
    }

    function openCategoryModal() {
        renderCategoryList();
        categoryModal.classList.add("show");
    }

    function closeModals() {
        productModal.classList.remove("show");
        categoryModal.classList.remove("show");
    }

    // Modal Event Bindings
    btnAddProduct.addEventListener("click", () => openProductModal());
    btnManageTypes.addEventListener("click", openCategoryModal);
    btnCloseProductModal.addEventListener("click", closeModals);
    btnCloseCategoryModal.addEventListener("click", closeModals);
    btnCancelProduct.addEventListener("click", closeModals);

    // Outside Click Close
    window.addEventListener("click", (e) => {
        if (e.target === productModal || e.target === categoryModal) closeModals();
    });

    /* --- Search & Filters Event Listeners --- */
    searchInput.addEventListener("input", renderProductsTable);
    filterTypeDropdown.addEventListener("change", renderProductsTable);

    // Bootstrap!
    fetchAllData();
});
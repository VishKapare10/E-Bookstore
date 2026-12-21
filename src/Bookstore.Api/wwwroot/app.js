/**
 * E-Commerce Bookstore Platform - Full Client State & REST API Connector (.NET 10)
 * AI Specialist Capstone Project
 */

// Initial Seed Products
const SEED_PRODUCTS = [
    {
        id: 1,
        title: "Building Microservices: Designing Fine-Grained Systems",
        isbn: "978-1492034025",
        authorName: "Sam Newman",
        brand: "O'Reilly Media",
        price: 45.99,
        discountPercent: 10.00,
        effectivePrice: 41.39,
        stockQuantity: 50,
        categoryId: 1,
        categoryName: "Cloud & DevOps",
        imageUrl: "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=400",
        rating: 4.8,
        deliveryDays: 2,
        tentativeDeliveryDate: calculateDeliveryDate(2),
        description: "Comprehensive guide to distributed architecture, service communication, and cloud native deployment patterns."
    },
    {
        id: 2,
        title: "Clean Code: A Handbook of Agile Software Craftsmanship",
        isbn: "978-0132350884",
        authorName: "Robert C. Martin (Uncle Bob)",
        brand: "Prentice Hall",
        price: 39.50,
        discountPercent: 15.00,
        effectivePrice: 33.58,
        stockQuantity: 40,
        categoryId: 3,
        categoryName: "Software Engineering",
        imageUrl: "https://images.unsplash.com/photo-1532012197267-da84d127e765?w=400",
        rating: 4.9,
        deliveryDays: 3,
        tentativeDeliveryDate: calculateDeliveryDate(3),
        description: "Even bad code can function. But if code isn't clean, it can bring a development organization to its knees."
    },
    {
        id: 3,
        title: "Designing Data-Intensive Applications",
        isbn: "978-1449373320",
        authorName: "Martin Fowler",
        brand: "O'Reilly Media",
        price: 49.99,
        discountPercent: 5.00,
        effectivePrice: 47.49,
        stockQuantity: 30,
        categoryId: 1,
        categoryName: "Cloud & DevOps",
        imageUrl: "https://images.unsplash.com/photo-1512820790803-83ca734da794?w=400",
        rating: 4.9,
        deliveryDays: 2,
        tentativeDeliveryDate: calculateDeliveryDate(2),
        description: "The big ideas behind reliable, scalable, and maintainable data systems in modern cloud environments."
    },
    {
        id: 4,
        title: "Deep Learning with Python & PyTorch",
        isbn: "978-1617294433",
        authorName: "Andrew Ng",
        brand: "MIT Press",
        price: 54.00,
        discountPercent: 12.00,
        effectivePrice: 47.52,
        stockQuantity: 25,
        categoryId: 2,
        categoryName: "Artificial Intelligence",
        imageUrl: "https://images.unsplash.com/photo-1516979187457-637abb4f9353?w=400",
        rating: 4.7,
        deliveryDays: 3,
        tentativeDeliveryDate: calculateDeliveryDate(3),
        description: "Practical guide to modern Neural Networks, Transformers, and Generative Models for practitioners."
    },
    {
        id: 5,
        title: "The Phoenix Project: A Novel about IT & DevOps",
        isbn: "978-1942788294",
        authorName: "Gene Kim",
        brand: "IT Revolution Press",
        price: 24.99,
        discountPercent: 20.00,
        effectivePrice: 19.99,
        stockQuantity: 60,
        categoryId: 5,
        categoryName: "Business & Leadership",
        imageUrl: "https://images.unsplash.com/photo-1497633762265-9d179a990aa6?w=400",
        rating: 4.8,
        deliveryDays: 1,
        tentativeDeliveryDate: calculateDeliveryDate(1),
        description: "A captivating business novel illustrating DevOps principles and team transformations."
    },
    {
        id: 6,
        title: "Generative AI on AWS & Hybrid Cloud",
        isbn: "978-1098159221",
        authorName: "Andrew Ng",
        brand: "O'Reilly Media",
        price: 58.00,
        discountPercent: 8.00,
        effectivePrice: 53.36,
        stockQuantity: 20,
        categoryId: 2,
        categoryName: "Artificial Intelligence",
        imageUrl: "https://images.unsplash.com/photo-1524995997946-a1c2e315a42f?w=400",
        rating: 4.6,
        deliveryDays: 2,
        tentativeDeliveryDate: calculateDeliveryDate(2),
        description: "Build production-ready LLM pipelines, RAG systems, and AI Agents in enterprise cloud environments."
    },
    {
        id: 7,
        title: "The Complete Sherlock Holmes",
        isbn: "978-0143107125",
        authorName: "Arthur Conan Doyle",
        brand: "Penguin Classics",
        price: 19.99,
        discountPercent: 25.00,
        effectivePrice: 14.99,
        stockQuantity: 80,
        categoryId: 4,
        categoryName: "Fiction & Literature",
        imageUrl: "https://images.unsplash.com/photo-1476275466078-4007374efbbe?w=400",
        rating: 4.9,
        deliveryDays: 4,
        tentativeDeliveryDate: calculateDeliveryDate(4),
        description: "The complete treasury of mystery tales featuring London's legendary consulting detective."
    }
];

// App State
let state = {
    products: [...SEED_PRODUCTS],
    currentCategory: null,
    currentBrand: "",
    sortBy: "id",
    sortDir: "asc",
    cart: {
        items: [],
        totalItems: 0,
        totalAmount: 0
    },
    orders: [
        {
            id: 1,
            orderNumber: "ORD-2026-89412",
            createdAt: new Date(Date.now() - 10 * 86400000).toISOString(),
            status: "DELIVERED",
            totalAmount: 85.49,
            discountAmount: 10.00,
            pointsRedeemed: 500,
            finalAmount: 70.49,
            tentativeDeliveryDate: calculateDeliveryDate(-7),
            eligibleForCancellation: false,
            items: [
                {
                    id: 1,
                    productId: 1,
                    productTitle: "Building Microservices: Designing Fine-Grained Systems",
                    authorName: "Sam Newman",
                    quantity: 1,
                    unitPrice: 45.99,
                    subtotal: 45.99
                },
                {
                    id: 2,
                    productId: 2,
                    productTitle: "Clean Code: A Handbook of Agile Software Craftsmanship",
                    authorName: "Robert C. Martin",
                    quantity: 1,
                    unitPrice: 39.50,
                    subtotal: 39.50
                }
            ],
            payment: {
                transactionId: "TXN-984128319",
                paymentMethod: "CREDIT_CARD",
                amount: 70.49,
                status: "COMPLETED"
            }
        },
        {
            id: 2,
            orderNumber: "ORD-2026-90234",
            createdAt: new Date(Date.now() - 6 * 3600000).toISOString(),
            status: "PROCESSING",
            totalAmount: 49.99,
            discountAmount: 2.50,
            pointsRedeemed: 0,
            finalAmount: 47.49,
            tentativeDeliveryDate: calculateDeliveryDate(2),
            eligibleForCancellation: true,
            items: [
                {
                    id: 3,
                    productId: 3,
                    productTitle: "Designing Data-Intensive Applications",
                    authorName: "Martin Fowler",
                    quantity: 1,
                    unitPrice: 49.99,
                    subtotal: 49.99
                }
            ],
            payment: {
                transactionId: "TXN-984192031",
                paymentMethod: "UPI",
                amount: 47.49,
                status: "COMPLETED"
            }
        }
    ],
    user: {
        id: 1,
        username: "john_doe",
        fullName: "John Doe",
        email: "john.doe@example.com",
        giftPoints: 1250,
        token: "mock-jwt-token"
    },
    addresses: [
        {
            id: 1,
            recipientName: "John Doe",
            street: "42 Embassy Tech Village, Outer Ring Road",
            city: "Bengaluru",
            state: "Karnataka",
            postalCode: "560103",
            country: "India",
            isDefault: true
        }
    ],
    selectedAddressId: 1,
    giftPointsApplied: 0
};

function calculateDeliveryDate(offsetDays) {
    const d = new Date();
    d.setDate(d.getDate() + offsetDays);
    return d.toISOString().split('T')[0];
}

// Lifecycle Init
document.addEventListener("DOMContentLoaded", () => {
    lucide.createIcons();
    fetchBackendData();
    renderProducts();
    renderRecommendations();
    updateCartUI();
    updateUserUI();
});

// Try to load from .NET 10 API or fallback to mock
async function fetchBackendData() {
    try {
        const res = await fetch("/api/products");
        if (res.ok) {
            const data = await res.json();
            if (data.data && data.data.content) {
                state.products = data.data.content;
                renderProducts();
            }
        }
    } catch (e) {
        // Run with state defaults
    }
}

// Navigation between views
function navigateTo(viewName) {
    document.querySelectorAll(".view-section").forEach(el => el.classList.add("hidden"));

    if (viewName === "home") {
        document.getElementById("viewHome").classList.remove("hidden");
    } else if (viewName === "cart") {
        document.getElementById("viewCart").classList.remove("hidden");
        renderCartView();
    } else if (viewName === "checkout") {
        if (state.cart.items.length === 0) {
            showToast("Your basket is empty", "error");
            navigateTo("home");
            return;
        }
        document.getElementById("viewCheckout").classList.remove("hidden");
        renderCheckoutView();
    } else if (viewName === "orders") {
        document.getElementById("viewOrders").classList.remove("hidden");
        renderOrdersView();
    } else if (viewName === "orderSuccess") {
        document.getElementById("viewOrderSuccess").classList.remove("hidden");
    }

    window.scrollTo({ top: 0, behavior: "smooth" });
    lucide.createIcons();
}

// Filter Categories (Journey 5)
function filterCategory(catId) {
    state.currentCategory = catId;
    document.querySelectorAll("#categoryNavList button").forEach(btn => {
        btn.classList.remove("font-semibold", "text-ibm-blue");
        btn.classList.add("text-gray-600");
    });

    const activeIndex = catId === null ? 0 : catId;
    const activeBtn = document.querySelectorAll("#categoryNavList button")[activeIndex];
    if (activeBtn) {
        activeBtn.classList.add("font-semibold", "text-ibm-blue");
        activeBtn.classList.remove("text-gray-600");
    }

    renderProducts();
}

// Brand Filter (Journey 6)
function handleBrandFilterChange() {
    state.currentBrand = document.getElementById("brandFilterSelect").value;
    renderProducts();
}

// Sort Filter
function handleSortChange() {
    const val = document.getElementById("sortSelect").value;
    const [field, dir] = val.split(",");
    state.sortBy = field;
    state.sortDir = dir;
    renderProducts();
}

// Global Search
function handleSearchKeyPress(e) {
    if (e.key === "Enter") {
        const query = document.getElementById("globalSearchInput").value.toLowerCase();
        let filtered = state.products.filter(p => 
            p.title.toLowerCase().includes(query) || 
            p.authorName.toLowerCase().includes(query) ||
            p.description.toLowerCase().includes(query)
        );
        renderProductList(filtered);
    }
}

// Render Products Grid
function renderProducts() {
    let list = [...state.products];

    if (state.currentCategory !== null) {
        list = list.filter(p => p.categoryId === state.currentCategory);
    }

    if (state.currentBrand) {
        list = list.filter(p => p.brand === state.currentBrand);
    }

    if (state.sortBy === "price") {
        list.sort((a, b) => state.sortDir === "asc" ? a.effectivePrice - b.effectivePrice : b.effectivePrice - a.effectivePrice);
    } else if (state.sortBy === "rating") {
        list.sort((a, b) => b.rating - a.rating);
    }

    renderProductList(list);
}

function renderProductList(list) {
    const grid = document.getElementById("productGrid");
    document.getElementById("productCount").innerText = list.length;

    if (list.length === 0) {
        grid.innerHTML = `
            <div class="col-span-full py-12 text-center text-gray-500">
                <i data-lucide="book-x" class="w-12 h-12 mx-auto mb-2 text-gray-400"></i>
                <p class="font-medium">No books found matching your selection.</p>
            </div>
        `;
        lucide.createIcons();
        return;
    }

    grid.innerHTML = list.map(p => `
        <div class="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden hover:shadow-md transition flex flex-col group">
            <div class="relative overflow-hidden cursor-pointer bg-gray-100 h-56 flex items-center justify-center p-4" onclick="openProductModal(${p.id})">
                <img src="${p.imageUrl}" alt="${p.title}" class="h-48 object-contain shadow-md group-hover:scale-105 transition duration-300">
                ${p.discountPercent > 0 ? `
                    <span class="absolute top-3 left-3 bg-red-600 text-white text-[11px] font-bold px-2 py-0.5 rounded shadow">
                        ${p.discountPercent}% OFF
                    </span>
                ` : ''}
                <span class="absolute bottom-2 right-2 bg-gray-900/80 text-white text-[10px] px-2 py-0.5 rounded flex items-center gap-1">
                    <i data-lucide="truck" class="w-3 h-3 text-blue-400"></i>
                    ${p.deliveryDays}d delivery
                </span>
            </div>

            <div class="p-4 flex-1 flex flex-col justify-between">
                <div>
                    <div class="text-[11px] text-gray-400 uppercase tracking-wider font-semibold mb-1">${p.brand || 'Publisher'}</div>
                    <h3 class="font-bold text-gray-900 text-sm line-clamp-2 hover:text-ibm-blue cursor-pointer" onclick="openProductModal(${p.id})">
                        ${p.title}
                    </h3>
                    <p class="text-xs text-gray-500 mt-1">${p.authorName}</p>
                </div>

                <div class="mt-4 pt-3 border-t border-gray-100 flex items-center justify-between">
                    <div>
                        <div class="text-base font-extrabold text-gray-900">$${p.effectivePrice.toFixed(2)}</div>
                        ${p.discountPercent > 0 ? `<div class="text-xs text-gray-400 line-through">$${p.price.toFixed(2)}</div>` : ''}
                    </div>
                    <button onclick="addToCart(${p.id})" class="bg-ibm-blue hover:bg-ibm-accent text-white p-2 rounded-lg transition shadow-sm flex items-center justify-center" title="Add to Basket">
                        <i data-lucide="shopping-cart" class="w-4 h-4"></i>
                    </button>
                </div>
            </div>
        </div>
    `).join("");

    lucide.createIcons();
}

// Product Details Modal (Journey 7)
function openProductModal(productId) {
    const product = state.products.find(p => p.id === productId);
    if (!product) return;

    const related = state.products.filter(p => p.categoryId === product.categoryId && p.id !== product.id).slice(0, 3);

    const modalContent = document.getElementById("productModalContent");
    modalContent.innerHTML = `
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div class="bg-gray-50 p-6 rounded-xl flex items-center justify-center">
                <img src="${product.imageUrl}" alt="${product.title}" class="max-h-64 object-contain shadow-lg rounded">
            </div>
            <div class="flex flex-col justify-between">
                <div>
                    <div class="flex items-center gap-2 mb-2">
                        <span class="text-xs font-semibold bg-blue-100 text-blue-800 px-2 py-0.5 rounded">${product.categoryName}</span>
                        <span class="text-xs text-gray-500">${product.brand}</span>
                    </div>
                    <h2 class="text-lg font-bold text-gray-900 mb-1">${product.title}</h2>
                    <p class="text-xs text-gray-600 mb-3">By <strong class="text-gray-900">${product.authorName}</strong> | ISBN: ${product.isbn}</p>
                    <p class="text-xs text-gray-700 leading-relaxed mb-4">${product.description}</p>
                    
                    <div class="bg-blue-50/70 border border-blue-200 rounded-lg p-2.5 mb-4 text-xs text-blue-900 flex items-center gap-2">
                        <i data-lucide="calendar" class="w-4 h-4 text-ibm-blue shrink-0"></i>
                        <span>Tentative Delivery: <strong class="underline">${product.tentativeDeliveryDate}</strong> (${product.deliveryDays} business days)</span>
                    </div>
                </div>

                <div class="pt-4 border-t border-gray-200 flex items-center justify-between">
                    <div>
                        <span class="text-2xl font-extrabold text-gray-900">$${product.effectivePrice.toFixed(2)}</span>
                        ${product.discountPercent > 0 ? `<span class="text-xs text-gray-400 line-through ml-2">$${product.price.toFixed(2)}</span>` : ''}
                    </div>
                    <button onclick="addToCart(${product.id}); closeProductModal();" class="bg-ibm-blue hover:bg-ibm-accent text-white px-4 py-2 rounded-lg text-sm font-semibold flex items-center gap-2 shadow transition">
                        <i data-lucide="shopping-cart" class="w-4 h-4"></i> Add to Basket
                    </button>
                </div>
            </div>
        </div>

        ${related.length > 0 ? `
            <div class="mt-8 pt-6 border-t border-gray-200">
                <h4 class="text-sm font-bold text-gray-900 mb-3">Related Books You Might Like:</h4>
                <div class="grid grid-cols-3 gap-3">
                    ${related.map(r => `
                        <div class="bg-gray-50 p-2.5 rounded-lg border border-gray-200 hover:border-ibm-blue cursor-pointer transition" onclick="openProductModal(${r.id})">
                            <p class="text-xs font-bold text-gray-900 truncate">${r.title}</p>
                            <p class="text-[10px] text-gray-500">${r.authorName}</p>
                            <p class="text-xs font-extrabold text-ibm-blue mt-1">$${r.effectivePrice.toFixed(2)}</p>
                        </div>
                    `).join('')}
                </div>
            </div>
        ` : ''}
    `;

    document.getElementById("productModal").classList.remove("hidden");
    lucide.createIcons();
}

function closeProductModal() {
    document.getElementById("productModal").classList.add("hidden");
}

// AI Recommendations (Customer Journey Feature)
function renderRecommendations() {
    const recGrid = document.getElementById("recommendedGrid");
    const recs = state.products.slice(0, 4);

    recGrid.innerHTML = recs.map(p => `
        <div class="bg-white p-3 rounded-lg border border-gray-200 hover:border-ibm-blue cursor-pointer transition shadow-sm flex items-center gap-3" onclick="openProductModal(${p.id})">
            <img src="${p.imageUrl}" alt="${p.title}" class="w-12 h-16 object-cover rounded shadow shrink-0">
            <div class="min-w-0">
                <h4 class="text-xs font-bold text-gray-900 truncate">${p.title}</h4>
                <p class="text-[10px] text-gray-500">${p.authorName}</p>
                <div class="flex items-center justify-between mt-1">
                    <span class="text-xs font-bold text-ibm-blue">$${p.effectivePrice.toFixed(2)}</span>
                    <button onclick="event.stopPropagation(); addToCart(${p.id});" class="text-xs bg-blue-50 text-ibm-blue hover:bg-ibm-blue hover:text-white px-2 py-0.5 rounded transition">
                        + Add
                    </button>
                </div>
            </div>
        </div>
    `).join("");

    lucide.createIcons();
}

// Shopping Cart Logic (Journey 8)
function addToCart(productId) {
    const product = state.products.find(p => p.id === productId);
    if (!product) return;

    const existing = state.cart.items.find(item => item.productId === productId);
    if (existing) {
        existing.quantity += 1;
        existing.subtotal = existing.quantity * existing.unitPrice;
    } else {
        state.cart.items.push({
            id: Date.now(),
            productId: product.id,
            productTitle: product.title,
            productImageUrl: product.imageUrl,
            authorName: product.authorName,
            quantity: 1,
            unitPrice: product.effectivePrice,
            subtotal: product.effectivePrice
        });
    }

    recalculateCart();
    showToast(`Added "${product.title}" to your basket!`, "success");
}

function updateCartItemQty(productId, qty) {
    const item = state.cart.items.find(i => i.productId === productId);
    if (!item) return;

    if (qty <= 0) {
        state.cart.items = state.cart.items.filter(i => i.productId !== productId);
    } else {
        item.quantity = qty;
        item.subtotal = item.quantity * item.unitPrice;
    }

    recalculateCart();
    renderCartView();
}

function recalculateCart() {
    state.cart.totalItems = state.cart.items.reduce((sum, item) => sum + item.quantity, 0);
    state.cart.totalAmount = state.cart.items.reduce((sum, item) => sum + item.subtotal, 0);
    updateCartUI();
}

function updateCartUI() {
    document.getElementById("cartCountBadge").innerText = state.cart.totalItems;
}

function renderCartView() {
    const container = document.getElementById("cartItemsContainer");
    
    if (state.cart.items.length === 0) {
        container.innerHTML = `
            <div class="p-12 text-center text-gray-500">
                <i data-lucide="shopping-bag" class="w-12 h-12 mx-auto mb-2 text-gray-300"></i>
                <p class="font-bold text-gray-800">Your basket is currently empty.</p>
                <button onclick="navigateTo('home')" class="mt-4 bg-ibm-blue text-white text-xs px-4 py-2 rounded-lg font-semibold">
                    Browse Books Catalogue
                </button>
            </div>
        `;
        document.getElementById("cartSubtotal").innerText = "$0.00";
        document.getElementById("cartTotal").innerText = "$0.00";
        lucide.createIcons();
        return;
    }

    container.innerHTML = state.cart.items.map(item => `
        <div class="p-4 flex items-center justify-between gap-4">
            <div class="flex items-center gap-4">
                <img src="${item.productImageUrl}" class="w-16 h-20 object-contain shadow rounded bg-gray-50 p-1">
                <div>
                    <h3 class="font-bold text-sm text-gray-900">${item.productTitle}</h3>
                    <p class="text-xs text-gray-500">${item.authorName}</p>
                    <p class="text-xs font-semibold text-ibm-blue mt-1">$${item.unitPrice.toFixed(2)} each</p>
                </div>
            </div>

            <div class="flex items-center gap-6">
                <!-- Quantity Controls -->
                <div class="flex items-center border border-gray-300 rounded-lg">
                    <button onclick="updateCartItemQty(${item.productId}, ${item.quantity - 1})" class="px-2.5 py-1 text-gray-600 hover:bg-gray-100 text-xs font-bold">-</button>
                    <span class="px-3 py-1 text-xs font-bold text-gray-900">${item.quantity}</span>
                    <button onclick="updateCartItemQty(${item.productId}, ${item.quantity + 1})" class="px-2.5 py-1 text-gray-600 hover:bg-gray-100 text-xs font-bold">+</button>
                </div>

                <div class="text-right min-w-[70px]">
                    <span class="font-extrabold text-sm text-gray-900">$${item.subtotal.toFixed(2)}</span>
                </div>

                <button onclick="updateCartItemQty(${item.productId}, 0)" class="text-red-500 hover:text-red-700 p-1.5" title="Remove">
                    <i data-lucide="trash-2" class="w-4 h-4"></i>
                </button>
            </div>
        </div>
    `).join("");

    document.getElementById("cartSubtotal").innerText = `$${state.cart.totalAmount.toFixed(2)}`;
    document.getElementById("cartTotal").innerText = `$${state.cart.totalAmount.toFixed(2)}`;
    lucide.createIcons();
}

// Checkout & Payment View (Journeys 9, 10, 11)
function renderCheckoutView() {
    renderAddressOptions();
    document.getElementById("checkoutGiftPointsAvailable").innerText = state.user.giftPoints;
    document.getElementById("checkoutGiftPointsCash").innerText = (state.user.giftPoints * 0.01).toFixed(2);
    
    updateCheckoutBill();
}

function renderAddressOptions() {
    const container = document.getElementById("addressOptionsContainer");
    container.innerHTML = state.addresses.map(a => `
        <label class="block p-3.5 border rounded-xl cursor-pointer transition ${state.selectedAddressId === a.id ? 'border-ibm-blue bg-blue-50/50' : 'border-gray-200 hover:border-gray-300'}">
            <div class="flex items-center justify-between">
                <div class="flex items-center gap-2">
                    <input type="radio" name="selectedAddress" value="${a.id}" ${state.selectedAddressId === a.id ? 'checked' : ''} onchange="state.selectedAddressId = ${a.id}; renderAddressOptions();">
                    <span class="text-xs font-bold text-gray-900">${a.recipientName}</span>
                    ${a.isDefault ? `<span class="text-[10px] bg-gray-200 text-gray-700 px-1.5 py-0.2 rounded">Default</span>` : ''}
                </div>
            </div>
            <p class="text-xs text-gray-600 mt-1 pl-5">${a.street}, ${a.city}, ${a.state} - ${a.postalCode}</p>
        </label>
    `).join("");
}

function handleGiftPointsInput() {
    // Live validation
}

function applyGiftPoints() {
    const input = document.getElementById("giftPointsToRedeemInput");
    const points = parseInt(input.value) || 0;

    if (points <= 0) {
        state.giftPointsApplied = 0;
        updateCheckoutBill();
        return;
    }

    if (points > state.user.giftPoints) {
        showToast("Cannot redeem more points than available!", "error");
        return;
    }

    state.giftPointsApplied = points;
    updateCheckoutBill();
    showToast(`Applied ${points} gift points ($${(points * 0.01).toFixed(2)} discount)!`, "success");
}

function updateCheckoutBill() {
    const subtotal = state.cart.totalAmount;
    const discount = state.giftPointsApplied * 0.01;
    const finalAmount = Math.max(0, subtotal - discount);

    document.getElementById("checkoutSubtotal").innerText = `$${subtotal.toFixed(2)}`;
    document.getElementById("checkoutDiscount").innerText = `-$${discount.toFixed(2)}`;
    document.getElementById("checkoutFinalAmount").innerText = `$${finalAmount.toFixed(2)}`;
    document.getElementById("btnPayAmount").innerText = finalAmount.toFixed(2);
}

// Complete Order & Payment Commit (Journeys 10, 11, 12)
function commitOrder() {
    const subtotal = state.cart.totalAmount;
    const discount = state.giftPointsApplied * 0.01;
    const finalAmount = Math.max(0, subtotal - discount);
    const orderNumber = `ORD-2026-${Math.floor(10000 + Math.random() * 90000)}`;
    const txnId = `TXN-${Math.floor(100000000 + Math.random() * 900000000)}`;
    const method = document.querySelector('input[name="paymentMethod"]:checked').value;

    const newOrder = {
        id: state.orders.length + 1,
        orderNumber: orderNumber,
        createdAt: new Date().toISOString(),
        status: "PROCESSING",
        totalAmount: subtotal,
        discountAmount: discount,
        pointsRedeemed: state.giftPointsApplied,
        finalAmount: finalAmount,
        tentativeDeliveryDate: calculateDeliveryDate(3),
        eligibleForCancellation: true,
        items: [...state.cart.items],
        payment: {
            transactionId: txnId,
            paymentMethod: method,
            amount: finalAmount,
            status: "COMPLETED"
        }
    };

    // Deduct points
    state.user.giftPoints -= state.giftPointsApplied;
    // Award 10 points per dollar spent
    state.user.giftPoints += Math.floor(finalAmount * 10);

    state.orders.unshift(newOrder);

    // Clear cart
    state.cart.items = [];
    recalculateCart();
    state.giftPointsApplied = 0;

    // Display confirmation
    document.getElementById("confirmOrderNumber").innerText = orderNumber;
    document.getElementById("confirmTxnId").innerText = txnId;
    document.getElementById("confirmDeliveryDate").innerText = `${newOrder.tentativeDeliveryDate} (3 Days)`;
    document.getElementById("confirmAmountPaid").innerText = `$${finalAmount.toFixed(2)}`;

    updateUserUI();
    navigateTo("orderSuccess");
}

// Order History View with 1-Click Buy In Again & 48h Cancel (Journeys 4 & 12)
function renderOrdersView() {
    const container = document.getElementById("orderHistoryContainer");

    if (state.orders.length === 0) {
        container.innerHTML = `
            <div class="bg-white rounded-xl p-12 text-center text-gray-500 border border-gray-200">
                <i data-lucide="package-x" class="w-12 h-12 mx-auto mb-2 text-gray-300"></i>
                <p class="font-bold text-gray-800">No past orders found.</p>
            </div>
        `;
        lucide.createIcons();
        return;
    }

    container.innerHTML = state.orders.map(o => `
        <div class="bg-white rounded-xl shadow-sm border border-gray-200 p-6 space-y-4">
            <div class="flex flex-col sm:flex-row sm:items-center justify-between pb-4 border-b border-gray-100 gap-2">
                <div>
                    <span class="text-xs text-gray-400 font-mono">Order Number</span>
                    <h3 class="font-bold text-sm text-gray-900">${o.orderNumber}</h3>
                    <span class="text-[11px] text-gray-500">Placed on ${new Date(o.createdAt).toLocaleDateString()}</span>
                </div>

                <div class="flex items-center gap-3">
                    <span class="text-xs px-2.5 py-1 rounded-full font-bold ${
                        o.status === 'DELIVERED' ? 'bg-green-100 text-green-800' :
                        o.status === 'PROCESSING' ? 'bg-blue-100 text-blue-800' : 'bg-red-100 text-red-800'
                    }">${o.status}</span>

                    <!-- 1-Click Buy In Again Button (Journey 4) -->
                    <button onclick="buyItAgain(${o.id})" class="bg-ibm-blue hover:bg-ibm-accent text-white text-xs font-semibold px-3 py-1.5 rounded-lg flex items-center gap-1.5 transition">
                        <i data-lucide="rotate-ccw" class="w-3.5 h-3.5"></i> Buy In Again
                    </button>

                    <!-- Cancel Order Button (48 hrs Window Policy - Journey 12) -->
                    ${o.eligibleForCancellation && o.status !== 'CANCELLED' ? `
                        <button onclick="cancelOrderPrompt(${o.id})" class="border border-red-300 hover:bg-red-50 text-red-600 text-xs font-semibold px-3 py-1.5 rounded-lg flex items-center gap-1.5 transition" title="Cancel within 48h">
                            <i data-lucide="x-circle" class="w-3.5 h-3.5"></i> Cancel Order (48h)
                        </button>
                    ` : ''}
                </div>
            </div>

            <!-- Items in order -->
            <div class="divide-y divide-gray-100">
                ${o.items.map(item => `
                    <div class="py-2.5 flex items-center justify-between text-xs">
                        <div>
                            <span class="font-semibold text-gray-900">${item.productTitle}</span>
                            <span class="text-gray-500 ml-2">x ${item.quantity}</span>
                        </div>
                        <span class="font-bold text-gray-900">$${item.subtotal.toFixed(2)}</span>
                    </div>
                `).join('')}
            </div>

            <!-- Total Footer -->
            <div class="pt-3 border-t border-gray-100 flex items-center justify-between text-xs text-gray-600">
                <div>
                    <span>Payment: <strong class="text-gray-900">${o.payment.paymentMethod}</strong> (Txn: ${o.payment.transactionId})</span>
                </div>
                <div class="text-right">
                    <span>Total Paid: <strong class="text-sm font-extrabold text-ibm-blue">$${o.finalAmount.toFixed(2)}</strong></span>
                </div>
            </div>
        </div>
    `).join("");

    lucide.createIcons();
}

// 1-Click "Buy In Again" (Journey 4)
function buyItAgain(orderId) {
    const order = state.orders.find(o => o.id === orderId);
    if (!order) return;

    order.items.forEach(item => {
        addToCart(item.productId);
    });

    showToast(`Items from order ${order.orderNumber} re-added to your basket!`, "success");
    navigateTo("cart");
}

// Cancel Order within 48 Hours (Journey 12)
function cancelOrderPrompt(orderId) {
    const order = state.orders.find(o => o.id === orderId);
    if (!order) return;

    if (confirm(`Are you sure you want to cancel order #${order.orderNumber}? Your payment and any redeemed points will be refunded immediately.`)) {
        order.status = "CANCELLED";
        order.eligibleForCancellation = false;
        
        // Refund points if any
        if (order.pointsRedeemed > 0) {
            state.user.giftPoints += order.pointsRedeemed;
            updateUserUI();
        }

        renderOrdersView();
        showToast(`Order #${order.orderNumber} cancelled. Refund processed!`, "success");
    }
}

function updateUserUI() {
    document.getElementById("headerGiftPoints").innerText = state.user.giftPoints;
}

// Toast Notifications
function showToast(message, type = "success") {
    const toast = document.getElementById("toastNotification");
    const msg = document.getElementById("toastMessage");
    const icon = document.getElementById("toastIcon");

    msg.innerText = message;
    toast.classList.remove("translate-y-20", "opacity-0");

    setTimeout(() => {
        toast.classList.add("translate-y-20", "opacity-0");
    }, 3500);
}

// Auth Modal
function openAuthModal() {
    document.getElementById("authModal").classList.remove("hidden");
}

function closeAuthModal() {
    document.getElementById("authModal").classList.add("hidden");
}

function handleLoginSubmit(e) {
    e.preventDefault();
    closeAuthModal();
    showToast("Signed in as " + state.user.fullName, "success");
}

// Architecture Modal
function openArchitectureModal() {
    document.getElementById("architectureModal").classList.remove("hidden");
    lucide.createIcons();
}

function closeArchitectureModal() {
    document.getElementById("architectureModal").classList.add("hidden");
}

// ensures that the JS runs after HTML elements exist.
// DOM is the bridge between HTML page and JavaScript, enabling dynamic, interactive web pages.
document.addEventListener("DOMContentLoaded", function () {

    // constants store references to the DOM elements to use
    const productSelect = document.querySelector(".productSelect"); 
    const priceInput = document.getElementById("priceInput");
    const priceHidden = document.getElementById("priceHidden");
    const quantityValue = document.getElementById("quantityValue");
    const quantityHidden = document.getElementById("quantityHidden");
    const addItemBtn = document.getElementById("addItemBtn");

    // Holds the current selected quantity
    let quantity = parseInt(quantityValue.textContent);
    // array that will hold all selected items, including their ID, name, price, quantity, and total.
    let items = [];

    // Show price when selecting product
    productSelect.addEventListener("change", function () {
        const productId = this.value;
        // if user doesn't select a product 
        if (!productId) return;

        // call GetProductPrice method and pass productId to it 
        fetch(`/Order/GetProductPrice?id=${productId}`)
            .then(res => res.json())
            .then(data => {
                priceInput.value = data.price;
                priceHidden.value = data.price;
            });
    });

    
    document.getElementById("incrementBtn").addEventListener("click", () => {
        quantity++;
        // value of quantity in the middel between buttons
        quantityValue.textContent = quantity;
        // hidden quantity that used in mvc 
        quantityHidden.value = quantity;
    });

    document.getElementById("decrementBtn").addEventListener("click", () => {
        if (quantity > 1) {
            quantity--;
            // value of quantity in the middel between buttons
            quantityValue.textContent = quantity;
            // hidden quantity that used in mvc 
            quantityHidden.value = quantity;
        }
    });

    // Add item to table
    addItemBtn.addEventListener("click", function () {

        // Read current selection
        const productId = productSelect.value; // for DB
        const productName = productSelect.options[productSelect.selectedIndex]?.text; // for display
        const price = parseFloat(priceHidden.value);

        // prevent user from adding rows in card without selecting an item
        if (!productId) {
            alert("Select product first");
            return;
        }

        // Prevent duplicate rows
        // if user choose an item and then choose the same item
        // it doesn't create a new row 
        // it adds it to the row that have the same product id 
        const existingItem = items.find(item => item.productId === productId);

        if (existingItem) {
            existingItem.quantity += quantity;
            existingItem.total = existingItem.quantity * existingItem.price;
        }
        // add a new row with new product
        else {
            items.push({
                productId,
                productName,
                quantity,
                price,
                total: price * quantity
            });
        }  
        // This updates the Selected Items table every time.
        renderTable();
        resetInputs();
    });

    function renderTable() {
        // Clears the table before rebuilding it.
        const tbody = document.querySelector("#selectedItemsTable tbody");
        tbody.innerHTML = "";

        // Loops through cart items.
        items.forEach((item, i) => {
            // Shows data to user.
            tbody.innerHTML += `
                <tr>
                    <td>${item.productName}</td>
                    <td>${item.quantity}</td>
                    <td>${item.price.toFixed(2)}</td>
                    <td>${item.total.toFixed(2)}</td>
                </tr>

                <input type="hidden" name="OrderDetails[${i}].ProductId" value="${item.productId}" />
                <input type="hidden" name="OrderDetails[${i}].QuantitySold" value="${item.quantity}" />
                <input type="hidden" name="OrderDetails[${i}].ItemsPrice" value="${item.price}" />
            `;
        });
    }

    function resetInputs() {
        // Clears the product dropdown, resets the quantity to 1, and clears price fields.
        // Prepares the form for the next item to be added.
        productSelect.value = "";
        priceInput.value = "";
        priceHidden.value = "";
        quantity = 1;
        quantityValue.textContent = 1;
        quantityHidden.value = 1;
    }

});
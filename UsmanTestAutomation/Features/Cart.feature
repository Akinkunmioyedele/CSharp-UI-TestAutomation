Feature: Cart 
  As a customer
  I want to add products to the cart and checkout
  So that I can purchase items whether I am logged in or not, if I provide valid details


  Scenario Outline:Cart_01_Verify a user can Checkout successfully when signed in
    When a user click on login link
    When a user Fill-in Username field with darmolyn
	And a user Fill-in Password field with schoolbag
	And a user click the Login button
    When a user clicks the <category> category link
    And a user selects the product <productName>
    And a user clicks Add to cart button
    Then a Product added alert message should be displayed
    And a user click on cart link
    And a user proceeds to checkout with valid details:
      | name     | country        | city       | creditCard   | month | year |
      | John Doe | United Kingdom | Manchester | 123456789012 | 12    | 2025 |
    And a confirmation message should be displayed containing Thank you for your purchase!

    Examples:
      | category | productName       |
      | Phones   | Samsung galaxy s6 |
      | Laptops  | MacBook Pro       |
      | Monitors | Apple monitor 24  |

  @positive
  Scenario Outline: Cart_02_Verify a user can Checkout successfully when not signed in
    When a user clicks the <category> category link
    And a user selects the product <productName>
    And a user clicks Add to cart button
    Then a Product added alert message should be displayed
    And a user click on cart link
    And a user proceeds to checkout with valid details:
    | name     | country        | city       | creditCard   | month | year |
    | John Doe | United Kingdom | Manchester | 123456789012 | 12    | 2025 |
    And a confirmation message should be displayed containing Thank you for your purchase!

    Examples:
      | category | productName   |
      | Phones   | Nexus 6       |
      | Laptops  | Sony vaio i7  |
      | Monitors | ASUS Full HD  |


 Scenario Outline: Cart_03_InvalidPurchase_Verify user cannot checkout with invalid details
    When a user clicks the <category> category link
    And a user selects the product <productName>
    And a user clicks Add to cart button
    Then a Product added alert message should be displayed
    And a user click on cart link
    And a user proceeds to checkout with invalid details:
    | name     | country        | city        | creditCard     | month | year  |
    | <name>   | <country>      | <city>       | <creditCard>   | <month> | <year> |
	Then a user must see an error message containing <expected_error_message>

Examples:
  | category | productName       | name       | country        | city       | creditCard   | month | year | expected_error_message               |
  #| Phones   | Samsung galaxy s6 | John Doe   | United Kingdom | Manchester | 1234abcd     | 12    | 2025 | "Invalid card number"                |
  | Laptops  | MacBook Pro       |            | UK             | London     | 987654321098 | 11    | 2026 | Please fill out Name and Creditcard. |
  #| Monitors | ASUS Full HD      | Jane Smith |                | London     | 123456789012 | 05    | 2024 | "Country is required"                |
  #| Phones   | Nexus 6           | Jane Smith | UK             |            | 111122223333 | 07    | 2023 | "City is required"                   |
  #| Laptops  | Sony vaio i7      | Jane Smith | UK             | London     | 4444abcd8888 | 13    | 2022 | "Month is invalid"                   |
  | Monitors | Apple monitor 24  | John Doe   | USA            | New York   |              | 12    | 1899 | Please fill out Name and Creditcard. |

  Scenario Outline: Cart_04_Verify a user can delete a product successfully when signed in
     When a user click on login link
     When a user Fill-in Username field with darmolyn
 	 And a user Fill-in Password field with schoolbag
	 And a user click the Login button
     When a user clicks the <category> category link
     And a user selects the product <productName>
     And a user clicks Add to cart button
     Then a Product added alert message should be displayed
     And a user click on cart link
     When a user deletes the product <productName> from the cart
     Then the product <productName> should no longer be displayed in the cart
   
    Examples:
      | category | productName       |
      | Phones   | Samsung galaxy s6 |
      | Laptops  | MacBook Pro       |
      | Monitors | Apple monitor 24  |


  Scenario Outline: Cart_05_Verify a user can delete a product successfully when not signed in
     When a user clicks the <category> category link
     And a user selects the product <productName>
     And a user clicks Add to cart button
     Then a Product added alert message should be displayed
     And a user click on cart link
     When a user deletes the product <productName> from the cart
     Then the product <productName> should no longer be displayed in the cart

    Examples:
      | category | productName   |
      | Phones   | Nexus 6       |
      | Laptops  | Sony vaio i7  |



   

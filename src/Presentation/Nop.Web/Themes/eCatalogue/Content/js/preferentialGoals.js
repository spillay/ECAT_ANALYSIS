console.log('preferentialGoals.js loaded');
// ====================================================
// BUDGET-TO-POINTS LOGIC - South African PPPFA Compliance
// ====================================================

document.addEventListener("DOMContentLoaded", function () {
  console.log("DOM is fully loaded and parsed!");
  ValidateValues();
});


// add goal button
var addGoal = function () {
  console.log("Add Goal button clicked!");
  const tbody = document.getElementById('preferential-goals-tbody');
  const noGoalsRow = tbody.querySelector('.no-goals-row');
  const template = document.getElementById('preferential-goal-row-template');
  let noRows = tbody.querySelectorAll('.preferential-goal-row').length;
  const newRow = template.content.cloneNode(true);
  //noRows = noRows + 1;
  const inputs = newRow.querySelectorAll('input, select');
  inputs.forEach(input => {
    if (input.name) {
      input.name = input.name.replace('{index}', noRows);
    }
    if (input.id) {
      input.id = input.id.replace('{index}', noRows);
    }
  });

  // Attach checkbox change listeners to the new row
  const checkboxes = newRow.querySelectorAll('.document-checkbox');
  console.log('Attaching listeners to', checkboxes.length, 'checkboxes in new row');
  checkboxes.forEach((checkbox, idx) => {
    console.log(`Checkbox ${idx}:`, checkbox.value);
    checkbox.addEventListener('change', handleDocumentCheckboxChange);
  });

  // Attach close button listener for dropdown
  const closeBtn = newRow.querySelector('.close-dropdown');
  if (closeBtn) {
    closeBtn.addEventListener('click', function () {
      const dropdown = this.closest('.required-docs-dropdown');
      if (dropdown) {
        dropdown.style.display = 'none';
      }
    });
  }
  tbody.appendChild(newRow);

  // Hide "no goals" message
  if (noGoalsRow) {
    noGoalsRow.style.display = 'none';
  }
  ValidateValues();
}
var clearGoals = function () {
  console.log("Clear Goals button clicked!");
  const tbody = document.getElementById('preferential-goals-tbody');
  let remainingRows = tbody.querySelectorAll('.preferential-goal-row');
  remainingRows.forEach(row => row.remove());
  ValidateValues();
}

// Function to update points cap based on budget value
function ValidateValues() {
  console.log('Updating points cap based on budget...');
  let points = document.getElementById("max-total-points").textContent
  console.log(points);
  const table = document.getElementById('preferential-goals-tbody');
  for (let i = 0; i < table.rows.length; i++) {
    const row = table.rows[i];
    const goals = row.cells[0].querySelector('select');
    if (goals.value == "") {
      goals.style.backgroundColor = 'white';
    } else {
      goals.style.backgroundColor = 'white';
    }
    console.log(`goals select ${goals}`);
    console.log(`goals select value start${goals.value}end`);
    //for (let j = 0; j < row.cells.length; j++) {
    //  console.log(`Row ${i + 1}, Col ${j + 1}: ${row.cells[j].textContent}: dropdown value: ${row.cells[j]}: child ${row.cells[j].childNodes[0]}`);
    //}
  }
  updateTotalPointsDisplay();
}

// Function to calculate total points (integers only)
function calculateTotalPoints() {
  const pointInputs = document.querySelectorAll('.preferential-goal-row .point-input');
  let total = 0;
  pointInputs.forEach(input => {
    const value = parseInt(input.value, 10) || 0;
    total += value;
  });
  //let currPoint = document.getElementById("current-total-points");
  //currPoint.textContent = total;
  return total;
}

// Function to update total points display with validation
function updateTotalPointsDisplay() {
  console.log('Updating total points display...');
  const maxTotalPoints = Number(document.getElementById("max-total-points").textContent);
  const currentTotal = Number(calculateTotalPoints());

  const currentTotalElement = document.getElementById('current-total-points');
  const validationMessageElement = document.getElementById('points-validation-message');

  if (!currentTotalElement || !validationMessageElement) return;

  currentTotalElement.textContent = currentTotal;

  // Remove existing validation classes
  currentTotalElement.classList.remove('points-valid', 'points-warning', 'points-error');
  validationMessageElement.textContent = '';
  validationMessageElement.className = 'points-validation-message';

  if (currentTotal === 0) {
    return;
  } else if (currentTotal === maxTotalPoints) {
    currentTotalElement.classList.add('points-valid');
    validationMessageElement.textContent = '✓ Perfect!';
    validationMessageElement.classList.add('success');
  } else if (currentTotal < maxTotalPoints) {
    const remaining = maxTotalPoints - currentTotal;
    currentTotalElement.classList.add('points-warning');
    validationMessageElement.textContent = `${remaining} points remaining`;
    validationMessageElement.classList.add('warning');
  } else {
    const excess = currentTotal - maxTotalPoints;
    currentTotalElement.classList.add('points-error');
    validationMessageElement.textContent = `${excess} points over limit!`;
    validationMessageElement.classList.add('error');
  }
}

// Function to prevent non-integer characters from being typed
function preventNonInteger(event) {
  const charCode = event.which || event.keyCode;

  // Allow: backspace, delete, tab, escape, enter
  if (charCode === 8 || charCode === 9 || charCode === 27 || charCode === 13 ||
    // Allow: Ctrl+A, Ctrl+C, Ctrl+V, Ctrl+X
    (charCode === 65 && event.ctrlKey === true) ||
    (charCode === 67 && event.ctrlKey === true) ||
    (charCode === 86 && event.ctrlKey === true) ||
    (charCode === 88 && event.ctrlKey === true)) {
    return true;
  }

  // Block: period (.), comma (,), minus (-), plus (+), e, E, and any other non-digit
  // Only allow digits 0-9 (charCode 48-57)
  if (charCode < 48 || charCode > 57) {
    event.preventDefault();

    // Show brief error message
    const input = event.target;
    const errorMessage = input.parentElement.querySelector('.point-error-message');
    if (errorMessage) {
      errorMessage.style.display = 'block';
      errorMessage.textContent = '⚠ Only digits 0-9 allowed';
      input.classList.add('has-error');

      setTimeout(() => {
        errorMessage.style.display = 'none';
        input.classList.remove('has-error');
      }, 2000);
    }

    return false;
  }

  return true;
}

// Function to enforce integer-only input (no decimals, no special characters)
var enforceIntegerOnly = function () {
  const errorMessage = this.parentElement.querySelector('.point-error-message');
  const originalValue = this.value;

  // Check if input contains invalid characters (anything other than digits)
  const hasInvalidChars = /[^0-9]/.test(originalValue);

  // Remove any non-digit characters
  let value = originalValue.replace(/[^0-9]/g, '');

  // Parse as integer
  let intValue = parseInt(value, 10);

  // Show error message if invalid characters were entered (e.g., from paste)
  if (hasInvalidChars && errorMessage) {
    errorMessage.style.display = 'block';
    errorMessage.textContent = '⚠ Only whole numbers allowed (no decimals or special characters)';
    this.classList.add('has-error');

    // Hide error message after 3 seconds
    setTimeout(() => {
      errorMessage.style.display = 'none';
      this.classList.remove('has-error');
    }, 3000);
  }

  // If value is NaN, clear the field
  if (isNaN(intValue)) {
    this.value = '';
    if (errorMessage) {
      errorMessage.style.display = 'none';
      this.classList.remove('has-error');
    }
    return;
  }

  // Enforce min/max constraints
  const min = parseInt(this.getAttribute('min'), 10) || 1;
  const max = parseInt(this.getAttribute('max'), 10) || 20;

  if (intValue < min) {
    intValue = min;
    if (errorMessage) {
      errorMessage.style.display = 'block';
      errorMessage.textContent = `⚠ Minimum value is ${min}`;
      this.classList.add('has-error');
      setTimeout(() => {
        errorMessage.style.display = 'none';
        this.classList.remove('has-error');
      }, 3000);
    }
  } else if (intValue > max) {
    intValue = max;
    if (errorMessage) {
      errorMessage.style.display = 'block';
      errorMessage.textContent = `⚠ Maximum value is ${max}`;
      this.classList.add('has-error');
      setTimeout(() => {
        errorMessage.style.display = 'none';
        this.classList.remove('has-error');
      }, 3000);
    }
  } else {
    // Clear error state if value is valid
    if (errorMessage) {
      errorMessage.style.display = 'none';
    }
    this.classList.remove('has-error');
  }

  // Update the field with the validated integer value
  this.value = intValue;

  // Update total points display
   updateTotalPointsDisplay();
  
};

// ====================================================
// EXISTING FUNCTIONS (keep all your existing code)
// ====================================================

// Initialize available documents array from server-side data
//if (!window.requiredDocuments) {
//  window.requiredDocuments = @Html.Raw(Json.Serialize(Model.DocumentNames));
//  console.log('Initialized requiredDocuments:', window.requiredDocuments);
//}

// updateTotalPointsDisplay Functions, combine to update row
var updateGoal = function () {
  console.log('Goal updated to:', this.value);
  const row = this.closest('tr');
  // Check if "other-goal" is selected
  if (this.value === 'other-goal') {
    console.log('Other Goal selected - opening custom goal modal');
    if (typeof window.openCustomGoalModal === 'function') {
      window.openCustomGoalModal(this, row);
    } else {
      console.error('openCustomGoalModal function not found');
    }
  } else {
    const template = row.parentElement;
    var value = template.firstChild.Value
    console.log('Row template value:', value);
  }
  ValidateValues();
}
var updatePercentage = function () {
  console.log('Percentage updated to:', this.value);
  ValidateValues();
}
var updatePoint = function () {
  console.log('Point updated to:', this.value);
  // Enforce integer-only on change event as well
  enforceIntegerOnly.call(this);
  ValidateValues();
}
var updateDocs = function () {
  console.log('Documents updated to:', this.value);
}
var dropdownActivate = function () {
  console.log(this);
  const container = this.parentElement;
  const dropdown = container.querySelector('.required-docs-dropdown');
  if (dropdown.style.display === 'none' || dropdown.style.display === '') {
    dropdown.style.display = 'block';
  } else {
    dropdown.style.display = 'none';
  }
};
var deleteRow = function () {
  const row = this.closest('tr');
  row.remove();
  updateTotalPointsDisplay();
};
var clearDocuments = function () {
  const footer = this.parentElement;
  const container = footer.parentElement;
  container.querySelectorAll('input[type="checkbox"]').forEach(checkbox => {
    checkbox.checked = false;
  });
}
var addDocuments = function () {
  console.log("adding documents--------------------------------------------------+++++++++++++++++++++++++++++++++++++++++");
  const footer = this.parentElement;
  const container = footer.parentElement;
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]:checked');
  console.log('Checked checkboxes:', checkboxes);
  const selectedDocs = Array.from(checkboxes).map(cb => cb.value);
  console.log('Selected documents:', selectedDocs);
  const hiddenInput = container.querySelector('.required-documents-input');
  console.log('Hidden input element:', hiddenInput);
  const selectedCount = container.querySelector('.selected-count');
  const button = container.parentElement.querySelector('.required-docs-button');
  const displaySpan = container.parentElement.querySelector('.selected-docs-display');
  console.log(`displaySpan ${displaySpan}`);

  // Update hidden input value
  if (hiddenInput) {
    hiddenInput.value = selectedDocs.join(',');
    console.log('Updated hidden input:', hiddenInput.value);
  }

  // Update count hidden input
  if (selectedCount) {
    selectedCount.value = selectedDocs.length;
    console.log('Updated count:', selectedDocs.length);
  }

  // Update the display text
  if (displaySpan) {
    if (selectedDocs.length === 0) {
      displaySpan.textContent = 'No documents selected';
    } else if (selectedDocs.length === 1) {
      displaySpan.textContent = '1 document selected';
    } else {
      displaySpan.textContent = selectedDocs.length + ' documents selected';
    }
  }

  // Update button styling to show it has selections
  if (button) {
    if (selectedDocs.length > 0) {
      button.classList.add('has-selection');
    } else {
      button.classList.remove('has-selection');
    }
  }

  console.log('About to close dropdown...');
  console.log('Footer:', footer);
  console.log('Container:', container);

  // Close the dropdown - the dropdown should be a parent of the footer
  const dropdown = footer.parentElement;
  console.log('Dropdown found:', dropdown);
  console.log('Dropdown classes:', dropdown ? dropdown.className : 'null');

  if (dropdown && dropdown.classList.contains('required-docs-dropdown')) {
    console.log('Hiding dropdown...');
    dropdown.style.display = 'none';
    console.log('Dropdown hidden successfully');
  } else {
    console.error('Could not find dropdown element');
  }
  console.log('Documents selection confirmed - dropdown process complete');
};

// Make functions globally accessible
window.addDocuments = addDocuments;
window.clearDocuments = clearDocuments;
window.deleteRow = deleteRow;
window.ValidateValues = ValidateValues;
window.calculateTotalPoints = calculateTotalPoints;
window.updateTotalPointsDisplay = updateTotalPointsDisplay;
window.enforceIntegerOnly = enforceIntegerOnly;
window.preventNonInteger = preventNonInteger;

// Handle checkbox changes to detect "Other Relevant Certifications" or similar
var handleDocumentCheckboxChange = function (e) {


  // Check if "Other" document option was checked (flexible matching)
  const isOtherDocument = this.value.toLowerCase().includes('other');

  if (isOtherDocument && this.checked) {
    console.log('Other document option checked - opening custom document modal');
    const container = this.closest('.required-documents-container');
    const goalIndex = Array.from(document.querySelectorAll('.required-documents-container')).indexOf(container);

    console.log('Container:', container);
    console.log('Goal Index:', goalIndex);

    // Open the custom document modal
    if (typeof window.openCustomDocumentModal === 'function') {
      console.log('Calling openCustomDocumentModal...');
      window.openCustomDocumentModal(container, goalIndex);
    } else {
      console.error('openCustomDocumentModal function not found');
    }
  }
};



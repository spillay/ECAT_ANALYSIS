const requiredDocuments = [
  'B-BBEE Certificate',
  'Proof of Company Registration',
  'Tax Clearance Certificate',
  'Proof of Address',
  'ID Documents of Owners/Directors',
  'CSD Registration Report',
  'Letter of Good Standing (COIDA)',
  'Proof of Banking Details',
  'Other Relevant Certifications'
];

// Make requiredDocuments globally accessible for the custom document modal
window.requiredDocuments = requiredDocuments;

function findBudgetInput() {
  var budgetInput = document.querySelector('input[type="text"][id*="budget"], input[type="text"][name*="budget"]');
  if (budgetInput) return budgetInput;

  var labels = document.querySelectorAll('.checkout-attributes label.text-prompt');
  for (var i = 0; i < labels.length; i++) {
    if (labels[i].textContent.toLowerCase().includes('budget')) {
      var dt = labels[i].closest('dt');
      if (dt) {
        var dd = dt.nextElementSibling;
        if (dd) {
          var input = dd.querySelector('input[type="text"]');
          if (input) return input;
        }
      }
    }
  }
  return null;
}
function updatePointsCap(config) {
  var maxPointsEl = document.getElementById('max-total-points');
  var budgetInput = findBudgetInput();
  if (!budgetInput) return;
  var rawValue = budgetInput.value.replace(/[^0-9.]/g, '');
  var budget = parseFloat(rawValue) || 0;
  var cap = (budget < 50000000) ? 20 : 10;
  if (maxPointsEl) maxPointsEl.textContent = cap;
  if (typeof updateTotalPointsDisplay === 'function') updateTotalPointsDisplay(config);
}

// Load available goals
async function loadAvailableGoals() {
  try {
    console.log('Loading available goals from API...');
    const resp = await fetch('/plugins/sita.core/preferential-goals/available', { credentials: 'same-origin' });
    console.log('API response status:', resp.status);
    if (resp.ok) {
      preferentialGoals = await resp.json();
      console.log('Loaded preferential goals:', preferentialGoals);
    } else {
      console.error('API response not OK:', resp.status, resp.statusText);
    }
  } catch (e) {
    console.error('Failed to load available goals', e);
  }
}

function setUp() {
  console.log("Checkout page setup complete.");
}
function getDraftKey(STORAGE_KEY) {
  const v = localStorage.getItem(STORAGE_KEY);
  return v ? v : null;
}
function setDraftKey(STORAGE_KEY,key) {
  if (key) localStorage.setItem(STORAGE_KEY, key);
}
// API helpers
async function apiGetDrafts(draftKey) {
  const url = draftKey ? `/plugins/sita.core/preferential-goals/drafts?draftKey=${draftKey}` : '/plugins/sita.core/preferential-goals/drafts';
  const resp = await fetch(url, { credentials: 'same-origin' });
  if (!resp.ok) return [];
  return await resp.json();
}

async function apiSaveRow(payload) {
  const resp = await fetch('/plugins/sita.core/preferential-goals', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  if (!resp.ok) throw new Error('Save failed');
  return await resp.json();
}

async function apiDeleteRow(id) {
  console.log("apiDeleteRow ", id);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/${id}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}
async function apiDeleteGoals(draft) {
  console.log("apiDeleteRow ", draft);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/all/${draft}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}

async function apiValidateCustomGoal(goalName) {
  const resp = await fetch('/plugins/sita.core/preferential-goals/validate-custom', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ GoalName: goalName })
  });
  if (!resp.ok) throw new Error('Validation failed');
  return await resp.json();
}


// Function to calculate total points
function calculateTotalPoints() {
  const pointInputs = document.querySelectorAll('.preferential-goal-row .point-input');
  let total = 0;

  pointInputs.forEach(input => {
    const value = parseFloat(input.value) || 0;
    total += value;
  });
  return Math.round(total * 10) / 10; // Round to 1 decimal place
}
// Function to update total points display and validation
function updateTotalPointsDisplay(config) {
  console.log('Updating total points display...',config);
  const currentTotal = calculateTotalPoints();
  const currentTotalElement = document.getElementById('current-total-points');
  const validationMessageElement = document.getElementById('points-validation-message');

  currentTotalElement.textContent = currentTotal;
  // Remove existing validation classes
  currentTotalElement.classList.remove('points-valid', 'points-warning', 'points-error');
  validationMessageElement.textContent = '';
  validationMessageElement.className = 'points-validation-message';

  if (currentTotal === 0) {
    // No validation message for zero
    return;
  } else if (currentTotal === config.maxTotalPoints) {
    // Exact match - valid
    currentTotalElement.classList.add('points-valid');
    validationMessageElement.textContent = '✓ Perfect!';
    validationMessageElement.classList.add('success');
  } else if (currentTotal < config.maxTotalPoints) {
    // Under limit - warning
    const remaining = config.maxTotalPoints - currentTotal;
    currentTotalElement.classList.add('points-warning');
    validationMessageElement.textContent = `${remaining} points remaining`;
    validationMessageElement.classList.add('warning');
  } else {
    // Over limit - error
    const excess = currentTotal - config.maxTotalPoints;
    currentTotalElement.classList.add('points-error');
    validationMessageElement.textContent = `${excess} points over limit!`;
    validationMessageElement.classList.add('error');
  }
}
// Function to add point input event listeners
function addPointInputListener(input,config) {
  input.addEventListener('input', function () {
    // Ensure value doesn't exceed individual max
    const value = parseFloat(this.value);
    if (value > 20) {
      this.value = 20;
    }
    if (value < 0) {
      this.value = 0;
    }
    updateTotalPointsDisplay(config);
  });

  input.addEventListener('blur', function () {
    // Format to 1 decimal place on blur
    const value = parseFloat(this.value);
    if (!isNaN(value)) {
      this.value = Math.round(value * 10) / 10;
      updateTotalPointsDisplay(config);
    }
  });
}
// Function to populate required documents dropdown
function populateRequiredDocumentsDropdown(container,goalIndex) {
  const dropdownContent = container.querySelector('.dropdown-content');
  dropdownContent.innerHTML = '';

  // Use the global requiredDocuments array
  const documents = window.requiredDocuments || requiredDocuments;
  
  documents.forEach(doc => {
    const checkboxContainer = document.createElement('div');
    checkboxContainer.className = 'checkbox-item';

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.value = doc;
    checkbox.id = `doc-${goalIndex}-${doc.replace(/\s+/g, '-').toLowerCase()}`;

    const label = document.createElement('label');
    label.htmlFor = checkbox.id;
    label.textContent = doc;

    checkboxContainer.appendChild(checkbox);
    checkboxContainer.appendChild(label);
    dropdownContent.appendChild(checkboxContainer);
  });
}

// Make functions globally accessible for the custom document modal
window.populateRequiredDocumentsDropdown = populateRequiredDocumentsDropdown;
window.updateSelectedDocuments = updateSelectedDocuments;
window.saveRowFromElement = saveRowFromElement;

// Function to update selected documents count and hidden input
function updateSelectedDocuments(container) {
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const selectedDocs = Array.from(checkboxes)
    .filter(cb => cb.checked)
    .map(cb => cb.value);

  const countSpan = container.querySelector('.selected-count');
  const hiddenInput = container.querySelector('.required-documents-input');
  const button = container.querySelector('.required-docs-button');

  hiddenInput.value = selectedDocs.join(', ');
  
  // Update button appearance and display selected documents
  if (selectedDocs.length > 0) {
    button.classList.add('has-selection');
    
    // Create HTML for selected documents list
    const docsHTML = selectedDocs.map(doc => `<div>${doc}</div>`).join('');
 countSpan.innerHTML = docsHTML;
  } else {
    button.classList.remove('has-selection');
    countSpan.textContent = 'No documents selected';
  }
}
// Function to setup required documents dropdown for a container
function setupRequiredDocumentsDropdown(container, goalIndex) {
  console.log('Setting up required documents dropdown for goalIndex:', goalIndex);
  
  const button = container.querySelector('.required-docs-button');
  const dropdown = container.querySelector('.required-docs-dropdown');
  const closeBtn = container.querySelector('.close-dropdown');
  const clearAllBtn = container.querySelector('.clear-all-btn');
  const selectAllBtn = container.querySelector('.select-all-btn');
  
  // Populate dropdown options
  populateRequiredDocumentsDropdown(container, goalIndex);
  
  // Ensure dropdown starts hidden
  dropdown.style.display = 'none';
  
  // Show/hide dropdown
  button.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    console.log('Documents button clicked');

    // Close other dropdowns first
    document.querySelectorAll('.required-docs-dropdown').forEach(dd => {
      if (dd !== dropdown) dd.style.display = 'none';
    });
    
    // Toggle current dropdown
  const isCurrentlyVisible = dropdown.style.display === 'block';
    dropdown.style.display = isCurrentlyVisible ? 'none' : 'block';

    if (dropdown.style.display === 'block') {
      dropdown.offsetHeight; // Force reflow
    }
  });

  closeBtn.addEventListener('click', function () {
    dropdown.style.display = 'none';
  });
  
  // Clear all selections
  clearAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = false);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Select all
  selectAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = true);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Attach checkbox event listeners
  attachCheckboxListeners(container, goalIndex);
}

// Separate function to attach checkbox listeners (can be called independently)
function attachCheckboxListeners(container, goalIndex) {
  console.log('Attaching checkbox listeners for goalIndex:', goalIndex);
  
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const dropdown = container.querySelector('.required-docs-dropdown');
  
  checkboxes.forEach(checkbox => {
    // Remove existing listeners to avoid duplicates
    const newCheckbox = checkbox.cloneNode(true);
    checkbox.parentNode.replaceChild(newCheckbox, checkbox);
    
    // Add new listener
    newCheckbox.addEventListener('change', function () {
      console.log('Checkbox changed:', this.value, 'Checked:', this.checked);
      
      // Check if "Other Relevant Certifications" was checked
      if (this.value === 'Other Relevant Certifications' && this.checked) {
        console.log('Opening custom document modal');
  
        // Close the dropdown
        if (dropdown) {
          dropdown.style.display = 'none';
    }
        
        // Open the custom document modal
        if (window.openCustomDocumentModal) {
        window.openCustomDocumentModal(container, goalIndex);
        } else {
      console.error('window.openCustomDocumentModal is not defined');
      }
      } else {
        updateSelectedDocuments(container);
     const row = container.closest('tr');
   if (row && window.saveRowFromElement) {
          saveRowFromElement(row);
        }
      }
    });
  });
}

// Make attachCheckboxListeners globally accessible
window.attachCheckboxListeners = attachCheckboxListeners;

//ADDED BY Elias
// Function to handle "Other Goal" selection
async function handleOtherGoalSelection(selectElement, row) {
  console.log('handleOtherGoalSelection called:', selectElement, row);
  if (window.openCustomGoalModal) {
    window.openCustomGoalModal(selectElement, row);
  } else {
    console.error('window.openCustomGoalModal is not defined');
    alert('Modal is loading. Please try again in a moment.');
    selectElement.value = '';
  }
}

// Make handleOtherGoalSelection globally accessible
window.handleOtherGoalSelection = handleOtherGoalSelection;

// Function to populate dropdown options
function populateGoalDropdown(selectElement) {
  console.log('Populating goal dropdown with:', preferentialGoals);
  // Keep the first "Select Goal" option
  const selectGoalOption = selectElement.querySelector('option[value=""]');
  selectElement.innerHTML = '';
  selectElement.appendChild(selectGoalOption);
  // Add all preferential goals
  Object.entries(preferentialGoals).forEach(([key, value]) => {
    console.log('Adding option:', key, '=', value);
    const option = document.createElement('option');
    option.value = key;
    option.textContent = value;
    selectElement.appendChild(option);
  });
}

// Make populateGoalDropdown globally accessible
window.populateGoalDropdown = populateGoalDropdown;

async function apiGetDrafts(draftKey) {
  const url = draftKey ? `/plugins/sita.core/preferential-goals/drafts?draftKey=${draftKey}` : '/plugins/sita.core/preferential-goals/drafts';
  const resp = await fetch(url, { credentials: 'same-origin' });
  if (!resp.ok) return [];
  return await resp.json();
}

async function apiSaveRow(payload) {
  const resp = await fetch('/plugins/sita.core/preferential-goals', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  if (!resp.ok) throw new Error('Save failed');
  return await resp.json();
}

async function apiDeleteRow(id) {
  console.log("apiDeleteRow ", id);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/${id}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}
async function apiDeleteGoals(draft) {
  console.log("apiDeleteRow ", draft);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/all/${draft}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}

async function apiValidateCustomGoal(goalName) {
  const resp = await fetch('/plugins/sita.core/preferential-goals/validate-custom', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ GoalName: goalName })
  });
  if (!resp.ok) throw new Error('Validation failed');
  return await resp.json();
}


// Function to calculate total points
function calculateTotalPoints() {
  const pointInputs = document.querySelectorAll('.preferential-goal-row .point-input');
  let total = 0;

  pointInputs.forEach(input => {
    const value = parseFloat(input.value) || 0;
    total += value;
  });
  return Math.round(total * 10) / 10; // Round to 1 decimal place
}
// Function to update total points display and validation
function updateTotalPointsDisplay(config) {
  console.log('Updating total points display...',config);
  const currentTotal = calculateTotalPoints();
  const currentTotalElement = document.getElementById('current-total-points');
  const validationMessageElement = document.getElementById('points-validation-message');

  currentTotalElement.textContent = currentTotal;
  // Remove existing validation classes
  currentTotalElement.classList.remove('points-valid', 'points-warning', 'points-error');
  validationMessageElement.textContent = '';
  validationMessageElement.className = 'points-validation-message';

  if (currentTotal === 0) {
    // No validation message for zero
    return;
  } else if (currentTotal === config.maxTotalPoints) {
    // Exact match - valid
    currentTotalElement.classList.add('points-valid');
    validationMessageElement.textContent = '✓ Perfect!';
    validationMessageElement.classList.add('success');
  } else if (currentTotal < config.maxTotalPoints) {
    // Under limit - warning
    const remaining = config.maxTotalPoints - currentTotal;
    currentTotalElement.classList.add('points-warning');
    validationMessageElement.textContent = `${remaining} points remaining`;
    validationMessageElement.classList.add('warning');
  } else {
    // Over limit - error
    const excess = currentTotal - config.maxTotalPoints;
    currentTotalElement.classList.add('points-error');
    validationMessageElement.textContent = `${excess} points over limit!`;
    validationMessageElement.classList.add('error');
  }
}
// Function to add point input event listeners
function addPointInputListener(input,config) {
  input.addEventListener('input', function () {
    // Ensure value doesn't exceed individual max
    const value = parseFloat(this.value);
    if (value > 20) {
      this.value = 20;
    }
    if (value < 0) {
      this.value = 0;
    }
    updateTotalPointsDisplay(config);
  });

  input.addEventListener('blur', function () {
    // Format to 1 decimal place on blur
    const value = parseFloat(this.value);
    if (!isNaN(value)) {
      this.value = Math.round(value * 10) / 10;
      updateTotalPointsDisplay(config);
    }
  });
}
// Function to populate required documents dropdown
function populateRequiredDocumentsDropdown(container,goalIndex) {
  const dropdownContent = container.querySelector('.dropdown-content');
  dropdownContent.innerHTML = '';

  // Use the global requiredDocuments array
  const documents = window.requiredDocuments || requiredDocuments;
  
  documents.forEach(doc => {
    const checkboxContainer = document.createElement('div');
    checkboxContainer.className = 'checkbox-item';

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.value = doc;
    checkbox.id = `doc-${goalIndex}-${doc.replace(/\s+/g, '-').toLowerCase()}`;

    const label = document.createElement('label');
    label.htmlFor = checkbox.id;
    label.textContent = doc;

    checkboxContainer.appendChild(checkbox);
    checkboxContainer.appendChild(label);
    dropdownContent.appendChild(checkboxContainer);
  });
}

// Make functions globally accessible for the custom document modal
window.populateRequiredDocumentsDropdown = populateRequiredDocumentsDropdown;
window.updateSelectedDocuments = updateSelectedDocuments;
window.saveRowFromElement = saveRowFromElement;

// Function to update selected documents count and hidden input
function updateSelectedDocuments(container) {
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const selectedDocs = Array.from(checkboxes)
    .filter(cb => cb.checked)
    .map(cb => cb.value);

  const countSpan = container.querySelector('.selected-count');
  const hiddenInput = container.querySelector('.required-documents-input');
  const button = container.querySelector('.required-docs-button');

  hiddenInput.value = selectedDocs.join(', ');
  
  // Update button appearance and display selected documents
  if (selectedDocs.length > 0) {
    button.classList.add('has-selection');
    
    // Create HTML for selected documents list
    const docsHTML = selectedDocs.map(doc => `<div>${doc}</div>`).join('');
 countSpan.innerHTML = docsHTML;
  } else {
    button.classList.remove('has-selection');
    countSpan.textContent = 'No documents selected';
  }
}
// Function to setup required documents dropdown for a container
function setupRequiredDocumentsDropdown(container, goalIndex) {
  console.log('Setting up required documents dropdown for goalIndex:', goalIndex);
  
  const button = container.querySelector('.required-docs-button');
  const dropdown = container.querySelector('.required-docs-dropdown');
  const closeBtn = container.querySelector('.close-dropdown');
  const clearAllBtn = container.querySelector('.clear-all-btn');
  const selectAllBtn = container.querySelector('.select-all-btn');
  
  // Populate dropdown options
  populateRequiredDocumentsDropdown(container, goalIndex);
  
  // Ensure dropdown starts hidden
  dropdown.style.display = 'none';
  
  // Show/hide dropdown
  button.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    console.log('Documents button clicked');

    // Close other dropdowns first
    document.querySelectorAll('.required-docs-dropdown').forEach(dd => {
      if (dd !== dropdown) dd.style.display = 'none';
    });
    
    // Toggle current dropdown
  const isCurrentlyVisible = dropdown.style.display === 'block';
    dropdown.style.display = isCurrentlyVisible ? 'none' : 'block';

    if (dropdown.style.display === 'block') {
      dropdown.offsetHeight; // Force reflow
    }
  });

  closeBtn.addEventListener('click', function () {
    dropdown.style.display = 'none';
  });
  
  // Clear all selections
  clearAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = false);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Select all
  selectAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = true);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Attach checkbox event listeners
  attachCheckboxListeners(container, goalIndex);
}

// Separate function to attach checkbox listeners (can be called independently)
function attachCheckboxListeners(container, goalIndex) {
  console.log('Attaching checkbox listeners for goalIndex:', goalIndex);
  
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const dropdown = container.querySelector('.required-docs-dropdown');
  
  checkboxes.forEach(checkbox => {
    // Remove existing listeners to avoid duplicates
    const newCheckbox = checkbox.cloneNode(true);
    checkbox.parentNode.replaceChild(newCheckbox, checkbox);
    
    // Add new listener
    newCheckbox.addEventListener('change', function () {
      console.log('Checkbox changed:', this.value, 'Checked:', this.checked);
      
      // Check if "Other Relevant Certifications" was checked
      if (this.value === 'Other Relevant Certifications' && this.checked) {
        console.log('Opening custom document modal');
  
        // Close the dropdown
        if (dropdown) {
          dropdown.style.display = 'none';
    }
        
        // Open the custom document modal
        if (window.openCustomDocumentModal) {
        window.openCustomDocumentModal(container, goalIndex);
        } else {
      console.error('window.openCustomDocumentModal is not defined');
      }
      } else {
        updateSelectedDocuments(container);
     const row = container.closest('tr');
   if (row && window.saveRowFromElement) {
          saveRowFromElement(row);
        }
      }
    });
  });
}

// Make attachCheckboxListeners globally accessible
window.attachCheckboxListeners = attachCheckboxListeners;

//ADDED BY Elias
// Function to handle "Other Goal" selection
async function handleOtherGoalSelection(selectElement, row) {
  console.log('handleOtherGoalSelection called:', selectElement, row);
  if (window.openCustomGoalModal) {
    window.openCustomGoalModal(selectElement, row);
  } else {
    console.error('window.openCustomGoalModal is not defined');
    alert('Modal is loading. Please try again in a moment.');
    selectElement.value = '';
  }
}

// Make handleOtherGoalSelection globally accessible
window.handleOtherGoalSelection = handleOtherGoalSelection;

// Function to populate dropdown options
function populateGoalDropdown(selectElement) {
  console.log('Populating goal dropdown with:', preferentialGoals);
  // Keep the first "Select Goal" option
  const selectGoalOption = selectElement.querySelector('option[value=""]');
  selectElement.innerHTML = '';
  selectElement.appendChild(selectGoalOption);
  // Add all preferential goals
  Object.entries(preferentialGoals).forEach(([key, value]) => {
    console.log('Adding option:', key, '=', value);
    const option = document.createElement('option');
    option.value = key;
    option.textContent = value;
    selectElement.appendChild(option);
  });
}

// Make populateGoalDropdown globally accessible
window.populateGoalDropdown = populateGoalDropdown;

async function apiGetDrafts(draftKey) {
  const url = draftKey ? `/plugins/sita.core/preferential-goals/drafts?draftKey=${draftKey}` : '/plugins/sita.core/preferential-goals/drafts';
  const resp = await fetch(url, { credentials: 'same-origin' });
  if (!resp.ok) return [];
  return await resp.json();
}

async function apiSaveRow(payload) {
  const resp = await fetch('/plugins/sita.core/preferential-goals', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  if (!resp.ok) throw new Error('Save failed');
  return await resp.json();
}

async function apiDeleteRow(id) {
  console.log("apiDeleteRow ", id);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/${id}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}
async function apiDeleteGoals(draft) {
  console.log("apiDeleteRow ", draft);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/all/${draft}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}

async function apiValidateCustomGoal(goalName) {
  const resp = await fetch('/plugins/sita.core/preferential-goals/validate-custom', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ GoalName: goalName })
  });
  if (!resp.ok) throw new Error('Validation failed');
  return await resp.json();
}


// Function to calculate total points
function calculateTotalPoints() {
  const pointInputs = document.querySelectorAll('.preferential-goal-row .point-input');
  let total = 0;

  pointInputs.forEach(input => {
    const value = parseFloat(input.value) || 0;
    total += value;
  });
  return Math.round(total * 10) / 10; // Round to 1 decimal place
}
// Function to update total points display and validation
function updateTotalPointsDisplay(config) {
  console.log('Updating total points display...',config);
  const currentTotal = calculateTotalPoints();
  const currentTotalElement = document.getElementById('current-total-points');
  const validationMessageElement = document.getElementById('points-validation-message');

  currentTotalElement.textContent = currentTotal;
  // Remove existing validation classes
  currentTotalElement.classList.remove('points-valid', 'points-warning', 'points-error');
  validationMessageElement.textContent = '';
  validationMessageElement.className = 'points-validation-message';

  if (currentTotal === 0) {
    // No validation message for zero
    return;
  } else if (currentTotal === config.maxTotalPoints) {
    // Exact match - valid
    currentTotalElement.classList.add('points-valid');
    validationMessageElement.textContent = '✓ Perfect!';
    validationMessageElement.classList.add('success');
  } else if (currentTotal < config.maxTotalPoints) {
    // Under limit - warning
    const remaining = config.maxTotalPoints - currentTotal;
    currentTotalElement.classList.add('points-warning');
    validationMessageElement.textContent = `${remaining} points remaining`;
    validationMessageElement.classList.add('warning');
  } else {
    // Over limit - error
    const excess = currentTotal - config.maxTotalPoints;
    currentTotalElement.classList.add('points-error');
    validationMessageElement.textContent = `${excess} points over limit!`;
    validationMessageElement.classList.add('error');
  }
}
// Function to add point input event listeners
function addPointInputListener(input,config) {
  input.addEventListener('input', function () {
    // Ensure value doesn't exceed individual max
    const value = parseFloat(this.value);
    if (value > 20) {
      this.value = 20;
    }
    if (value < 0) {
      this.value = 0;
    }
    updateTotalPointsDisplay(config);
  });

  input.addEventListener('blur', function () {
    // Format to 1 decimal place on blur
    const value = parseFloat(this.value);
    if (!isNaN(value)) {
      this.value = Math.round(value * 10) / 10;
      updateTotalPointsDisplay(config);
    }
  });
}
// Function to populate required documents dropdown
function populateRequiredDocumentsDropdown(container,goalIndex) {
  const dropdownContent = container.querySelector('.dropdown-content');
  dropdownContent.innerHTML = '';

  // Use the global requiredDocuments array
  const documents = window.requiredDocuments || requiredDocuments;
  
  documents.forEach(doc => {
    const checkboxContainer = document.createElement('div');
    checkboxContainer.className = 'checkbox-item';

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.value = doc;
    checkbox.id = `doc-${goalIndex}-${doc.replace(/\s+/g, '-').toLowerCase()}`;

    const label = document.createElement('label');
    label.htmlFor = checkbox.id;
    label.textContent = doc;

    checkboxContainer.appendChild(checkbox);
    checkboxContainer.appendChild(label);
    dropdownContent.appendChild(checkboxContainer);
  });
}

// Make functions globally accessible for the custom document modal
window.populateRequiredDocumentsDropdown = populateRequiredDocumentsDropdown;
window.updateSelectedDocuments = updateSelectedDocuments;
window.saveRowFromElement = saveRowFromElement;

// Function to update selected documents count and hidden input
function updateSelectedDocuments(container) {
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const selectedDocs = Array.from(checkboxes)
    .filter(cb => cb.checked)
    .map(cb => cb.value);

  const countSpan = container.querySelector('.selected-count');
  const hiddenInput = container.querySelector('.required-documents-input');
  const button = container.querySelector('.required-docs-button');

  hiddenInput.value = selectedDocs.join(', ');
  
  // Update button appearance and display selected documents
  if (selectedDocs.length > 0) {
    button.classList.add('has-selection');
    
    // Create HTML for selected documents list
    const docsHTML = selectedDocs.map(doc => `<div>${doc}</div>`).join('');
 countSpan.innerHTML = docsHTML;
  } else {
    button.classList.remove('has-selection');
    countSpan.textContent = 'No documents selected';
  }
}
// Function to setup required documents dropdown for a container
function setupRequiredDocumentsDropdown(container, goalIndex) {
  console.log('Setting up required documents dropdown for goalIndex:', goalIndex);
  
  const button = container.querySelector('.required-docs-button');
  const dropdown = container.querySelector('.required-docs-dropdown');
  const closeBtn = container.querySelector('.close-dropdown');
  const clearAllBtn = container.querySelector('.clear-all-btn');
  const selectAllBtn = container.querySelector('.select-all-btn');
  
  // Populate dropdown options
  populateRequiredDocumentsDropdown(container, goalIndex);
  
  // Ensure dropdown starts hidden
  dropdown.style.display = 'none';
  
  // Show/hide dropdown
  button.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    console.log('Documents button clicked');

    // Close other dropdowns first
    document.querySelectorAll('.required-docs-dropdown').forEach(dd => {
      if (dd !== dropdown) dd.style.display = 'none';
    });
    
    // Toggle current dropdown
  const isCurrentlyVisible = dropdown.style.display === 'block';
    dropdown.style.display = isCurrentlyVisible ? 'none' : 'block';

    if (dropdown.style.display === 'block') {
      dropdown.offsetHeight; // Force reflow
    }
  });

  closeBtn.addEventListener('click', function () {
    dropdown.style.display = 'none';
  });
  
  // Clear all selections
  clearAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = false);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Select all
  selectAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = true);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Attach checkbox event listeners
  attachCheckboxListeners(container, goalIndex);
}

// Separate function to attach checkbox listeners (can be called independently)
function attachCheckboxListeners(container, goalIndex) {
  console.log('Attaching checkbox listeners for goalIndex:', goalIndex);
  
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const dropdown = container.querySelector('.required-docs-dropdown');
  
  checkboxes.forEach(checkbox => {
    // Remove existing listeners to avoid duplicates
    const newCheckbox = checkbox.cloneNode(true);
    checkbox.parentNode.replaceChild(newCheckbox, checkbox);
    
    // Add new listener
    newCheckbox.addEventListener('change', function () {
      console.log('Checkbox changed:', this.value, 'Checked:', this.checked);
      
      // Check if "Other Relevant Certifications" was checked
      if (this.value === 'Other Relevant Certifications' && this.checked) {
        console.log('Opening custom document modal');
  
        // Close the dropdown
        if (dropdown) {
          dropdown.style.display = 'none';
    }
        
        // Open the custom document modal
        if (window.openCustomDocumentModal) {
        window.openCustomDocumentModal(container, goalIndex);
        } else {
      console.error('window.openCustomDocumentModal is not defined');
      }
      } else {
        updateSelectedDocuments(container);
     const row = container.closest('tr');
   if (row && window.saveRowFromElement) {
          saveRowFromElement(row);
        }
      }
    });
  });
}

// Make attachCheckboxListeners globally accessible
window.attachCheckboxListeners = attachCheckboxListeners;

//ADDED BY Elias
// Function to handle "Other Goal" selection
async function handleOtherGoalSelection(selectElement, row) {
  console.log('handleOtherGoalSelection called:', selectElement, row);
  if (window.openCustomGoalModal) {
    window.openCustomGoalModal(selectElement, row);
  } else {
    console.error('window.openCustomGoalModal is not defined');
    alert('Modal is loading. Please try again in a moment.');
    selectElement.value = '';
  }
}

// Make handleOtherGoalSelection globally accessible
window.handleOtherGoalSelection = handleOtherGoalSelection;

// Function to populate dropdown options
function populateGoalDropdown(selectElement) {
  console.log('Populating goal dropdown with:', preferentialGoals);
  // Keep the first "Select Goal" option
  const selectGoalOption = selectElement.querySelector('option[value=""]');
  selectElement.innerHTML = '';
  selectElement.appendChild(selectGoalOption);
  // Add all preferential goals
  Object.entries(preferentialGoals).forEach(([key, value]) => {
    console.log('Adding option:', key, '=', value);
    const option = document.createElement('option');
    option.value = key;
    option.textContent = value;
    selectElement.appendChild(option);
  });
}

// Make populateGoalDropdown globally accessible
window.populateGoalDropdown = populateGoalDropdown;

async function apiGetDrafts(draftKey) {
  const url = draftKey ? `/plugins/sita.core/preferential-goals/drafts?draftKey=${draftKey}` : '/plugins/sita.core/preferential-goals/drafts';
  const resp = await fetch(url, { credentials: 'same-origin' });
  if (!resp.ok) return [];
  return await resp.json();
}

async function apiSaveRow(payload) {
  const resp = await fetch('/plugins/sita.core/preferential-goals', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  if (!resp.ok) throw new Error('Save failed');
  return await resp.json();
}

async function apiDeleteRow(id) {
  console.log("apiDeleteRow ", id);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/${id}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}
async function apiDeleteGoals(draft) {
  console.log("apiDeleteRow ", draft);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/all/${draft}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}

async function apiValidateCustomGoal(goalName) {
  const resp = await fetch('/plugins/sita.core/preferential-goals/validate-custom', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ GoalName: goalName })
  });
  if (!resp.ok) throw new Error('Validation failed');
  return await resp.json();
}


// Function to calculate total points
function calculateTotalPoints() {
  const pointInputs = document.querySelectorAll('.preferential-goal-row .point-input');
  let total = 0;

  pointInputs.forEach(input => {
    const value = parseFloat(input.value) || 0;
    total += value;
  });
  return Math.round(total * 10) / 10; // Round to 1 decimal place
}
// Function to update total points display and validation
function updateTotalPointsDisplay(config) {
  console.log('Updating total points display...',config);
  const currentTotal = calculateTotalPoints();
  const currentTotalElement = document.getElementById('current-total-points');
  const validationMessageElement = document.getElementById('points-validation-message');

  currentTotalElement.textContent = currentTotal;
  // Remove existing validation classes
  currentTotalElement.classList.remove('points-valid', 'points-warning', 'points-error');
  validationMessageElement.textContent = '';
  validationMessageElement.className = 'points-validation-message';

  if (currentTotal === 0) {
    // No validation message for zero
    return;
  } else if (currentTotal === config.maxTotalPoints) {
    // Exact match - valid
    currentTotalElement.classList.add('points-valid');
    validationMessageElement.textContent = '✓ Perfect!';
    validationMessageElement.classList.add('success');
  } else if (currentTotal < config.maxTotalPoints) {
    // Under limit - warning
    const remaining = config.maxTotalPoints - currentTotal;
    currentTotalElement.classList.add('points-warning');
    validationMessageElement.textContent = `${remaining} points remaining`;
    validationMessageElement.classList.add('warning');
  } else {
    // Over limit - error
    const excess = currentTotal - config.maxTotalPoints;
    currentTotalElement.classList.add('points-error');
    validationMessageElement.textContent = `${excess} points over limit!`;
    validationMessageElement.classList.add('error');
  }
}
// Function to add point input event listeners
function addPointInputListener(input,config) {
  input.addEventListener('input', function () {
    // Ensure value doesn't exceed individual max
    const value = parseFloat(this.value);
    if (value > 20) {
      this.value = 20;
    }
    if (value < 0) {
      this.value = 0;
    }
    updateTotalPointsDisplay(config);
  });

  input.addEventListener('blur', function () {
    // Format to 1 decimal place on blur
    const value = parseFloat(this.value);
    if (!isNaN(value)) {
      this.value = Math.round(value * 10) / 10;
      updateTotalPointsDisplay(config);
    }
  });
}
// Function to populate required documents dropdown
function populateRequiredDocumentsDropdown(container,goalIndex) {
  const dropdownContent = container.querySelector('.dropdown-content');
  dropdownContent.innerHTML = '';

  // Use the global requiredDocuments array
  const documents = window.requiredDocuments || requiredDocuments;
  
  documents.forEach(doc => {
    const checkboxContainer = document.createElement('div');
    checkboxContainer.className = 'checkbox-item';

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.value = doc;
    checkbox.id = `doc-${goalIndex}-${doc.replace(/\s+/g, '-').toLowerCase()}`;

    const label = document.createElement('label');
    label.htmlFor = checkbox.id;
    label.textContent = doc;

    checkboxContainer.appendChild(checkbox);
    checkboxContainer.appendChild(label);
    dropdownContent.appendChild(checkboxContainer);
  });
}

// Make functions globally accessible for the custom document modal
window.populateRequiredDocumentsDropdown = populateRequiredDocumentsDropdown;
window.updateSelectedDocuments = updateSelectedDocuments;
window.saveRowFromElement = saveRowFromElement;

// Function to update selected documents count and hidden input
function updateSelectedDocuments(container) {
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const selectedDocs = Array.from(checkboxes)
    .filter(cb => cb.checked)
    .map(cb => cb.value);

  const countSpan = container.querySelector('.selected-count');
  const hiddenInput = container.querySelector('.required-documents-input');
  const button = container.querySelector('.required-docs-button');

  hiddenInput.value = selectedDocs.join(', ');
  
  // Update button appearance and display selected documents
  if (selectedDocs.length > 0) {
    button.classList.add('has-selection');
    
    // Create HTML for selected documents list
    const docsHTML = selectedDocs.map(doc => `<div>${doc}</div>`).join('');
 countSpan.innerHTML = docsHTML;
  } else {
    button.classList.remove('has-selection');
    countSpan.textContent = 'No documents selected';
  }
}
// Function to setup required documents dropdown for a container
function setupRequiredDocumentsDropdown(container, goalIndex) {
  console.log('Setting up required documents dropdown for goalIndex:', goalIndex);
  
  const button = container.querySelector('.required-docs-button');
  const dropdown = container.querySelector('.required-docs-dropdown');
  const closeBtn = container.querySelector('.close-dropdown');
  const clearAllBtn = container.querySelector('.clear-all-btn');
  const selectAllBtn = container.querySelector('.select-all-btn');
  
  // Populate dropdown options
  populateRequiredDocumentsDropdown(container, goalIndex);
  
  // Ensure dropdown starts hidden
  dropdown.style.display = 'none';
  
  // Show/hide dropdown
  button.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    console.log('Documents button clicked');

    // Close other dropdowns first
    document.querySelectorAll('.required-docs-dropdown').forEach(dd => {
      if (dd !== dropdown) dd.style.display = 'none';
    });
    
    // Toggle current dropdown
  const isCurrentlyVisible = dropdown.style.display === 'block';
    dropdown.style.display = isCurrentlyVisible ? 'none' : 'block';

    if (dropdown.style.display === 'block') {
      dropdown.offsetHeight; // Force reflow
    }
  });

  closeBtn.addEventListener('click', function () {
    dropdown.style.display = 'none';
  });
  
  // Clear all selections
  clearAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = false);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Select all
  selectAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = true);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Attach checkbox event listeners
  attachCheckboxListeners(container, goalIndex);
}

// Separate function to attach checkbox listeners (can be called independently)
function attachCheckboxListeners(container, goalIndex) {
  console.log('Attaching checkbox listeners for goalIndex:', goalIndex);
  
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const dropdown = container.querySelector('.required-docs-dropdown');
  
  checkboxes.forEach(checkbox => {
    // Remove existing listeners to avoid duplicates
    const newCheckbox = checkbox.cloneNode(true);
    checkbox.parentNode.replaceChild(newCheckbox, checkbox);
    
    // Add new listener
    newCheckbox.addEventListener('change', function () {
      console.log('Checkbox changed:', this.value, 'Checked:', this.checked);
      
      // Check if "Other Relevant Certifications" was checked
      if (this.value === 'Other Relevant Certifications' && this.checked) {
        console.log('Opening custom document modal');
  
        // Close the dropdown
        if (dropdown) {
          dropdown.style.display = 'none';
    }
        
        // Open the custom document modal
        if (window.openCustomDocumentModal) {
        window.openCustomDocumentModal(container, goalIndex);
        } else {
      console.error('window.openCustomDocumentModal is not defined');
      }
      } else {
        updateSelectedDocuments(container);
     const row = container.closest('tr');
   if (row && window.saveRowFromElement) {
          saveRowFromElement(row);
        }
      }
    });
  });
}

// Make attachCheckboxListeners globally accessible
window.attachCheckboxListeners = attachCheckboxListeners;

//ADDED BY Elias
// Function to handle "Other Goal" selection
async function handleOtherGoalSelection(selectElement, row) {
  console.log('handleOtherGoalSelection called:', selectElement, row);
  if (window.openCustomGoalModal) {
    window.openCustomGoalModal(selectElement, row);
  } else {
    console.error('window.openCustomGoalModal is not defined');
    alert('Modal is loading. Please try again in a moment.');
    selectElement.value = '';
  }
}

// Make handleOtherGoalSelection globally accessible
window.handleOtherGoalSelection = handleOtherGoalSelection;

// Function to populate dropdown options
function populateGoalDropdown(selectElement) {
  console.log('Populating goal dropdown with:', preferentialGoals);
  // Keep the first "Select Goal" option
  const selectGoalOption = selectElement.querySelector('option[value=""]');
  selectElement.innerHTML = '';
  selectElement.appendChild(selectGoalOption);
  // Add all preferential goals
  Object.entries(preferentialGoals).forEach(([key, value]) => {
    console.log('Adding option:', key, '=', value);
    const option = document.createElement('option');
    option.value = key;
    option.textContent = value;
    selectElement.appendChild(option);
  });
}

// Make populateGoalDropdown globally accessible
window.populateGoalDropdown = populateGoalDropdown;

async function apiGetDrafts(draftKey) {
  const url = draftKey ? `/plugins/sita.core/preferential-goals/drafts?draftKey=${draftKey}` : '/plugins/sita.core/preferential-goals/drafts';
  const resp = await fetch(url, { credentials: 'same-origin' });
  if (!resp.ok) return [];
  return await resp.json();
}

async function apiSaveRow(payload) {
  const resp = await fetch('/plugins/sita.core/preferential-goals', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  if (!resp.ok) throw new Error('Save failed');
  return await resp.json();
}

async function apiDeleteRow(id) {
  console.log("apiDeleteRow ", id);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/${id}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}
async function apiDeleteGoals(draft) {
  console.log("apiDeleteRow ", draft);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/all/${draft}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}

async function apiValidateCustomGoal(goalName) {
  const resp = await fetch('/plugins/sita.core/preferential-goals/validate-custom', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ GoalName: goalName })
  });
  if (!resp.ok) throw new Error('Validation failed');
  return await resp.json();
}


// Function to calculate total points
function calculateTotalPoints() {
  const pointInputs = document.querySelectorAll('.preferential-goal-row .point-input');
  let total = 0;

  pointInputs.forEach(input => {
    const value = parseFloat(input.value) || 0;
    total += value;
  });
  return Math.round(total * 10) / 10; // Round to 1 decimal place
}
// Function to update total points display and validation
function updateTotalPointsDisplay(config) {
  console.log('Updating total points display...',config);
  const currentTotal = calculateTotalPoints();
  const currentTotalElement = document.getElementById('current-total-points');
  const validationMessageElement = document.getElementById('points-validation-message');

  currentTotalElement.textContent = currentTotal;
  // Remove existing validation classes
  currentTotalElement.classList.remove('points-valid', 'points-warning', 'points-error');
  validationMessageElement.textContent = '';
  validationMessageElement.className = 'points-validation-message';

  if (currentTotal === 0) {
    // No validation message for zero
    return;
  } else if (currentTotal === config.maxTotalPoints) {
    // Exact match - valid
    currentTotalElement.classList.add('points-valid');
    validationMessageElement.textContent = '✓ Perfect!';
    validationMessageElement.classList.add('success');
  } else if (currentTotal < config.maxTotalPoints) {
    // Under limit - warning
    const remaining = config.maxTotalPoints - currentTotal;
    currentTotalElement.classList.add('points-warning');
    validationMessageElement.textContent = `${remaining} points remaining`;
    validationMessageElement.classList.add('warning');
  } else {
    // Over limit - error
    const excess = currentTotal - config.maxTotalPoints;
    currentTotalElement.classList.add('points-error');
    validationMessageElement.textContent = `${excess} points over limit!`;
    validationMessageElement.classList.add('error');
  }
}
// Function to add point input event listeners
function addPointInputListener(input,config) {
  input.addEventListener('input', function () {
    // Ensure value doesn't exceed individual max
    const value = parseFloat(this.value);
    if (value > 20) {
      this.value = 20;
    }
    if (value < 0) {
      this.value = 0;
    }
    updateTotalPointsDisplay(config);
  });

  input.addEventListener('blur', function () {
    // Format to 1 decimal place on blur
    const value = parseFloat(this.value);
    if (!isNaN(value)) {
      this.value = Math.round(value * 10) / 10;
      updateTotalPointsDisplay(config);
    }
  });
}
// Function to populate required documents dropdown
function populateRequiredDocumentsDropdown(container,goalIndex) {
  const dropdownContent = container.querySelector('.dropdown-content');
  dropdownContent.innerHTML = '';

  // Use the global requiredDocuments array
  const documents = window.requiredDocuments || requiredDocuments;
  
  documents.forEach(doc => {
    const checkboxContainer = document.createElement('div');
    checkboxContainer.className = 'checkbox-item';

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.value = doc;
    checkbox.id = `doc-${goalIndex}-${doc.replace(/\s+/g, '-').toLowerCase()}`;

    const label = document.createElement('label');
    label.htmlFor = checkbox.id;
    label.textContent = doc;

    checkboxContainer.appendChild(checkbox);
    checkboxContainer.appendChild(label);
    dropdownContent.appendChild(checkboxContainer);
  });
}

// Make functions globally accessible for the custom document modal
window.populateRequiredDocumentsDropdown = populateRequiredDocumentsDropdown;
window.updateSelectedDocuments = updateSelectedDocuments;
window.saveRowFromElement = saveRowFromElement;

// Function to update selected documents count and hidden input
function updateSelectedDocuments(container) {
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const selectedDocs = Array.from(checkboxes)
    .filter(cb => cb.checked)
    .map(cb => cb.value);

  const countSpan = container.querySelector('.selected-count');
  const hiddenInput = container.querySelector('.required-documents-input');
  const button = container.querySelector('.required-docs-button');

  hiddenInput.value = selectedDocs.join(', ');
  
  // Update button appearance and display selected documents
  if (selectedDocs.length > 0) {
    button.classList.add('has-selection');
    
    // Create HTML for selected documents list
    const docsHTML = selectedDocs.map(doc => `<div>${doc}</div>`).join('');
 countSpan.innerHTML = docsHTML;
  } else {
    button.classList.remove('has-selection');
    countSpan.textContent = 'No documents selected';
  }
}
// Function to setup required documents dropdown for a container
function setupRequiredDocumentsDropdown(container, goalIndex) {
  console.log('Setting up required documents dropdown for goalIndex:', goalIndex);
  
  const button = container.querySelector('.required-docs-button');
  const dropdown = container.querySelector('.required-docs-dropdown');
  const closeBtn = container.querySelector('.close-dropdown');
  const clearAllBtn = container.querySelector('.clear-all-btn');
  const selectAllBtn = container.querySelector('.select-all-btn');
  
  // Populate dropdown options
  populateRequiredDocumentsDropdown(container, goalIndex);
  
  // Ensure dropdown starts hidden
  dropdown.style.display = 'none';
  
  // Show/hide dropdown
  button.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    console.log('Documents button clicked');

    // Close other dropdowns first
    document.querySelectorAll('.required-docs-dropdown').forEach(dd => {
      if (dd !== dropdown) dd.style.display = 'none';
    });
    
    // Toggle current dropdown
  const isCurrentlyVisible = dropdown.style.display === 'block';
    dropdown.style.display = isCurrentlyVisible ? 'none' : 'block';

    if (dropdown.style.display === 'block') {
      dropdown.offsetHeight; // Force reflow
    }
  });

  closeBtn.addEventListener('click', function () {
    dropdown.style.display = 'none';
  });
  
  // Clear all selections
  clearAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = false);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Select all
  selectAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = true);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Attach checkbox event listeners
  attachCheckboxListeners(container, goalIndex);
}

// Separate function to attach checkbox listeners (can be called independently)
function attachCheckboxListeners(container, goalIndex) {
  console.log('Attaching checkbox listeners for goalIndex:', goalIndex);
  
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const dropdown = container.querySelector('.required-docs-dropdown');
  
  checkboxes.forEach(checkbox => {
    // Remove existing listeners to avoid duplicates
    const newCheckbox = checkbox.cloneNode(true);
    checkbox.parentNode.replaceChild(newCheckbox, checkbox);
    
    // Add new listener
    newCheckbox.addEventListener('change', function () {
      console.log('Checkbox changed:', this.value, 'Checked:', this.checked);
      
      // Check if "Other Relevant Certifications" was checked
      if (this.value === 'Other Relevant Certifications' && this.checked) {
        console.log('Opening custom document modal');
  
        // Close the dropdown
        if (dropdown) {
          dropdown.style.display = 'none';
    }
        
        // Open the custom document modal
        if (window.openCustomDocumentModal) {
        window.openCustomDocumentModal(container, goalIndex);
        } else {
      console.error('window.openCustomDocumentModal is not defined');
      }
      } else {
        updateSelectedDocuments(container);
     const row = container.closest('tr');
   if (row && window.saveRowFromElement) {
          saveRowFromElement(row);
        }
      }
    });
  });
}

// Make attachCheckboxListeners globally accessible
window.attachCheckboxListeners = attachCheckboxListeners;

//ADDED BY Elias
// Function to handle "Other Goal" selection
async function handleOtherGoalSelection(selectElement, row) {
  console.log('handleOtherGoalSelection called:', selectElement, row);
  if (window.openCustomGoalModal) {
    window.openCustomGoalModal(selectElement, row);
  } else {
    console.error('window.openCustomGoalModal is not defined');
    alert('Modal is loading. Please try again in a moment.');
    selectElement.value = '';
  }
}

// Make handleOtherGoalSelection globally accessible
window.handleOtherGoalSelection = handleOtherGoalSelection;

// Function to populate dropdown options
function populateGoalDropdown(selectElement) {
  console.log('Populating goal dropdown with:', preferentialGoals);
  // Keep the first "Select Goal" option
  const selectGoalOption = selectElement.querySelector('option[value=""]');
  selectElement.innerHTML = '';
  selectElement.appendChild(selectGoalOption);
  // Add all preferential goals
  Object.entries(preferentialGoals).forEach(([key, value]) => {
    console.log('Adding option:', key, '=', value);
    const option = document.createElement('option');
    option.value = key;
    option.textContent = value;
    selectElement.appendChild(option);
  });
}

// Make populateGoalDropdown globally accessible
window.populateGoalDropdown = populateGoalDropdown;

async function apiGetDrafts(draftKey) {
  const url = draftKey ? `/plugins/sita.core/preferential-goals/drafts?draftKey=${draftKey}` : '/plugins/sita.core/preferential-goals/drafts';
  const resp = await fetch(url, { credentials: 'same-origin' });
  if (!resp.ok) return [];
  return await resp.json();
}

async function apiSaveRow(payload) {
  const resp = await fetch('/plugins/sita.core/preferential-goals', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  if (!resp.ok) throw new Error('Save failed');
  return await resp.json();
}

async function apiDeleteRow(id) {
  console.log("apiDeleteRow ", id);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/${id}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}
async function apiDeleteGoals(draft) {
  console.log("apiDeleteRow ", draft);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/all/${draft}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}

async function apiValidateCustomGoal(goalName) {
  const resp = await fetch('/plugins/sita.core/preferential-goals/validate-custom', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ GoalName: goalName })
  });
  if (!resp.ok) throw new Error('Validation failed');
  return await resp.json();
}


// Function to calculate total points
function calculateTotalPoints() {
  const pointInputs = document.querySelectorAll('.preferential-goal-row .point-input');
  let total = 0;

  pointInputs.forEach(input => {
    const value = parseFloat(input.value) || 0;
    total += value;
  });
  return Math.round(total * 10) / 10; // Round to 1 decimal place
}
// Function to update total points display and validation
function updateTotalPointsDisplay(config) {
  console.log('Updating total points display...',config);
  const currentTotal = calculateTotalPoints();
  const currentTotalElement = document.getElementById('current-total-points');
  const validationMessageElement = document.getElementById('points-validation-message');

  currentTotalElement.textContent = currentTotal;
  // Remove existing validation classes
  currentTotalElement.classList.remove('points-valid', 'points-warning', 'points-error');
  validationMessageElement.textContent = '';
  validationMessageElement.className = 'points-validation-message';

  if (currentTotal === 0) {
    // No validation message for zero
    return;
  } else if (currentTotal === config.maxTotalPoints) {
    // Exact match - valid
    currentTotalElement.classList.add('points-valid');
    validationMessageElement.textContent = '✓ Perfect!';
    validationMessageElement.classList.add('success');
  } else if (currentTotal < config.maxTotalPoints) {
    // Under limit - warning
    const remaining = config.maxTotalPoints - currentTotal;
    currentTotalElement.classList.add('points-warning');
    validationMessageElement.textContent = `${remaining} points remaining`;
    validationMessageElement.classList.add('warning');
  } else {
    // Over limit - error
    const excess = currentTotal - config.maxTotalPoints;
    currentTotalElement.classList.add('points-error');
    validationMessageElement.textContent = `${excess} points over limit!`;
    validationMessageElement.classList.add('error');
  }
}
// Function to add point input event listeners
function addPointInputListener(input,config) {
  input.addEventListener('input', function () {
    // Ensure value doesn't exceed individual max
    const value = parseFloat(this.value);
    if (value > 20) {
      this.value = 20;
    }
    if (value < 0) {
      this.value = 0;
    }
    updateTotalPointsDisplay(config);
  });

  input.addEventListener('blur', function () {
    // Format to 1 decimal place on blur
    const value = parseFloat(this.value);
    if (!isNaN(value)) {
      this.value = Math.round(value * 10) / 10;
      updateTotalPointsDisplay(config);
    }
  });
}
// Function to populate required documents dropdown
function populateRequiredDocumentsDropdown(container,goalIndex) {
  const dropdownContent = container.querySelector('.dropdown-content');
  dropdownContent.innerHTML = '';

  // Use the global requiredDocuments array
  const documents = window.requiredDocuments || requiredDocuments;
  
  documents.forEach(doc => {
    const checkboxContainer = document.createElement('div');
    checkboxContainer.className = 'checkbox-item';

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.value = doc;
    checkbox.id = `doc-${goalIndex}-${doc.replace(/\s+/g, '-').toLowerCase()}`;

    const label = document.createElement('label');
    label.htmlFor = checkbox.id;
    label.textContent = doc;

    checkboxContainer.appendChild(checkbox);
    checkboxContainer.appendChild(label);
    dropdownContent.appendChild(checkboxContainer);
  });
}

// Make functions globally accessible for the custom document modal
window.populateRequiredDocumentsDropdown = populateRequiredDocumentsDropdown;
window.updateSelectedDocuments = updateSelectedDocuments;
window.saveRowFromElement = saveRowFromElement;

// Function to update selected documents count and hidden input
function updateSelectedDocuments(container) {
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const selectedDocs = Array.from(checkboxes)
    .filter(cb => cb.checked)
    .map(cb => cb.value);

  const countSpan = container.querySelector('.selected-count');
  const hiddenInput = container.querySelector('.required-documents-input');
  const button = container.querySelector('.required-docs-button');

  hiddenInput.value = selectedDocs.join(', ');
  
  // Update button appearance and display selected documents
  if (selectedDocs.length > 0) {
    button.classList.add('has-selection');
    
    // Create HTML for selected documents list
    const docsHTML = selectedDocs.map(doc => `<div>${doc}</div>`).join('');
 countSpan.innerHTML = docsHTML;
  } else {
    button.classList.remove('has-selection');
    countSpan.textContent = 'No documents selected';
  }
}
// Function to setup required documents dropdown for a container
function setupRequiredDocumentsDropdown(container, goalIndex) {
  console.log('Setting up required documents dropdown for goalIndex:', goalIndex);
  
  const button = container.querySelector('.required-docs-button');
  const dropdown = container.querySelector('.required-docs-dropdown');
  const closeBtn = container.querySelector('.close-dropdown');
  const clearAllBtn = container.querySelector('.clear-all-btn');
  const selectAllBtn = container.querySelector('.select-all-btn');
  
  // Populate dropdown options
  populateRequiredDocumentsDropdown(container, goalIndex);
  
  // Ensure dropdown starts hidden
  dropdown.style.display = 'none';
  
  // Show/hide dropdown
  button.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    console.log('Documents button clicked');

    // Close other dropdowns first
    document.querySelectorAll('.required-docs-dropdown').forEach(dd => {
      if (dd !== dropdown) dd.style.display = 'none';
    });
    
    // Toggle current dropdown
  const isCurrentlyVisible = dropdown.style.display === 'block';
    dropdown.style.display = isCurrentlyVisible ? 'none' : 'block';

    if (dropdown.style.display === 'block') {
      dropdown.offsetHeight; // Force reflow
    }
  });

  closeBtn.addEventListener('click', function () {
    dropdown.style.display = 'none';
  });
  
  // Clear all selections
  clearAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = false);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Select all
  selectAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = true);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Attach checkbox event listeners
  attachCheckboxListeners(container, goalIndex);
}

// Separate function to attach checkbox listeners (can be called independently)
function attachCheckboxListeners(container, goalIndex) {
  console.log('Attaching checkbox listeners for goalIndex:', goalIndex);
  
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const dropdown = container.querySelector('.required-docs-dropdown');
  
  checkboxes.forEach(checkbox => {
    // Remove existing listeners to avoid duplicates
    const newCheckbox = checkbox.cloneNode(true);
    checkbox.parentNode.replaceChild(newCheckbox, checkbox);
    
    // Add new listener
    newCheckbox.addEventListener('change', function () {
      console.log('Checkbox changed:', this.value, 'Checked:', this.checked);
      
      // Check if "Other Relevant Certifications" was checked
      if (this.value === 'Other Relevant Certifications' && this.checked) {
        console.log('Opening custom document modal');
  
        // Close the dropdown
        if (dropdown) {
          dropdown.style.display = 'none';
    }
        
        // Open the custom document modal
        if (window.openCustomDocumentModal) {
        window.openCustomDocumentModal(container, goalIndex);
        } else {
      console.error('window.openCustomDocumentModal is not defined');
      }
      } else {
        updateSelectedDocuments(container);
     const row = container.closest('tr');
   if (row && window.saveRowFromElement) {
          saveRowFromElement(row);
        }
      }
    });
  });
}

// Make attachCheckboxListeners globally accessible
window.attachCheckboxListeners = attachCheckboxListeners;

//ADDED BY Elias
// Function to handle "Other Goal" selection
async function handleOtherGoalSelection(selectElement, row) {
  console.log('handleOtherGoalSelection called:', selectElement, row);
  if (window.openCustomGoalModal) {
    window.openCustomGoalModal(selectElement, row);
  } else {
    console.error('window.openCustomGoalModal is not defined');
    alert('Modal is loading. Please try again in a moment.');
    selectElement.value = '';
  }
}

// Make handleOtherGoalSelection globally accessible
window.handleOtherGoalSelection = handleOtherGoalSelection;

// Function to populate dropdown options
function populateGoalDropdown(selectElement) {
  console.log('Populating goal dropdown with:', preferentialGoals);
  // Keep the first "Select Goal" option
  const selectGoalOption = selectElement.querySelector('option[value=""]');
  selectElement.innerHTML = '';
  selectElement.appendChild(selectGoalOption);
  // Add all preferential goals
  Object.entries(preferentialGoals).forEach(([key, value]) => {
    console.log('Adding option:', key, '=', value);
    const option = document.createElement('option');
    option.value = key;
    option.textContent = value;
    selectElement.appendChild(option);
  });
}

// Make populateGoalDropdown globally accessible
window.populateGoalDropdown = populateGoalDropdown;

async function apiGetDrafts(draftKey) {
  const url = draftKey ? `/plugins/sita.core/preferential-goals/drafts?draftKey=${draftKey}` : '/plugins/sita.core/preferential-goals/drafts';
  const resp = await fetch(url, { credentials: 'same-origin' });
  if (!resp.ok) return [];
  return await resp.json();
}

async function apiSaveRow(payload) {
  const resp = await fetch('/plugins/sita.core/preferential-goals', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });
  if (!resp.ok) throw new Error('Save failed');
  return await resp.json();
}

async function apiDeleteRow(id) {
  console.log("apiDeleteRow ", id);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/${id}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}
async function apiDeleteGoals(draft) {
  console.log("apiDeleteRow ", draft);
  const resp = await fetch(`/plugins/sita.core/preferential-goals/all/${draft}`, {
    method: 'DELETE',
    credentials: 'same-origin'
  });
  if (!resp.ok) throw new Error('Delete failed');
  return await resp.json();
}

async function apiValidateCustomGoal(goalName) {
  const resp = await fetch('/plugins/sita.core/preferential-goals/validate-custom', {
    method: 'POST',
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ GoalName: goalName })
  });
  if (!resp.ok) throw new Error('Validation failed');
  return await resp.json();
}


// Function to calculate total points
function calculateTotalPoints() {
  const pointInputs = document.querySelectorAll('.preferential-goal-row .point-input');
  let total = 0;

  pointInputs.forEach(input => {
    const value = parseFloat(input.value) || 0;
    total += value;
  });
  return Math.round(total * 10) / 10; // Round to 1 decimal place
}
// Function to update total points display and validation
function updateTotalPointsDisplay(config) {
  console.log('Updating total points display...',config);
  const currentTotal = calculateTotalPoints();
  const currentTotalElement = document.getElementById('current-total-points');
  const validationMessageElement = document.getElementById('points-validation-message');

  currentTotalElement.textContent = currentTotal;
  // Remove existing validation classes
  currentTotalElement.classList.remove('points-valid', 'points-warning', 'points-error');
  validationMessageElement.textContent = '';
  validationMessageElement.className = 'points-validation-message';

  if (currentTotal === 0) {
    // No validation message for zero
    return;
  } else if (currentTotal === config.maxTotalPoints) {
    // Exact match - valid
    currentTotalElement.classList.add('points-valid');
    validationMessageElement.textContent = '✓ Perfect!';
    validationMessageElement.classList.add('success');
  } else if (currentTotal < config.maxTotalPoints) {
    // Under limit - warning
    const remaining = config.maxTotalPoints - currentTotal;
    currentTotalElement.classList.add('points-warning');
    validationMessageElement.textContent = `${remaining} points remaining`;
    validationMessageElement.classList.add('warning');
  } else {
    // Over limit - error
    const excess = currentTotal - config.maxTotalPoints;
    currentTotalElement.classList.add('points-error');
    validationMessageElement.textContent = `${excess} points over limit!`;
    validationMessageElement.classList.add('error');
  }
}
// Function to add point input event listeners
function addPointInputListener(input,config) {
  input.addEventListener('input', function () {
    // Ensure value doesn't exceed individual max
    const value = parseFloat(this.value);
    if (value > 20) {
      this.value = 20;
    }
    if (value < 0) {
      this.value = 0;
    }
    updateTotalPointsDisplay(config);
  });

  input.addEventListener('blur', function () {
    // Format to 1 decimal place on blur
    const value = parseFloat(this.value);
    if (!isNaN(value)) {
      this.value = Math.round(value * 10) / 10;
      updateTotalPointsDisplay(config);
    }
  });
}
// Function to populate required documents dropdown
function populateRequiredDocumentsDropdown(container,goalIndex) {
  const dropdownContent = container.querySelector('.dropdown-content');
  dropdownContent.innerHTML = '';

  // Use the global requiredDocuments array
  const documents = window.requiredDocuments || requiredDocuments;
  
  documents.forEach(doc => {
    const checkboxContainer = document.createElement('div');
    checkboxContainer.className = 'checkbox-item';

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.value = doc;
    checkbox.id = `doc-${goalIndex}-${doc.replace(/\s+/g, '-').toLowerCase()}`;

    const label = document.createElement('label');
    label.htmlFor = checkbox.id;
    label.textContent = doc;

    checkboxContainer.appendChild(checkbox);
    checkboxContainer.appendChild(label);
    dropdownContent.appendChild(checkboxContainer);
  });
}

// Make functions globally accessible for the custom document modal
window.populateRequiredDocumentsDropdown = populateRequiredDocumentsDropdown;
window.updateSelectedDocuments = updateSelectedDocuments;
window.saveRowFromElement = saveRowFromElement;

// Function to update selected documents count and hidden input
function updateSelectedDocuments(container) {
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const selectedDocs = Array.from(checkboxes)
    .filter(cb => cb.checked)
    .map(cb => cb.value);

  const countSpan = container.querySelector('.selected-count');
  const hiddenInput = container.querySelector('.required-documents-input');
  const button = container.querySelector('.required-docs-button');

  hiddenInput.value = selectedDocs.join(', ');
  
  // Update button appearance and display selected documents
  if (selectedDocs.length > 0) {
    button.classList.add('has-selection');
    
    // Create HTML for selected documents list
    const docsHTML = selectedDocs.map(doc => `<div>${doc}</div>`).join('');
 countSpan.innerHTML = docsHTML;
  } else {
    button.classList.remove('has-selection');
    countSpan.textContent = 'No documents selected';
  }
}
// Function to setup required documents dropdown for a container
function setupRequiredDocumentsDropdown(container, goalIndex) {
  console.log('Setting up required documents dropdown for goalIndex:', goalIndex);
  
  const button = container.querySelector('.required-docs-button');
  const dropdown = container.querySelector('.required-docs-dropdown');
  const closeBtn = container.querySelector('.close-dropdown');
  const clearAllBtn = container.querySelector('.clear-all-btn');
  const selectAllBtn = container.querySelector('.select-all-btn');
  
  // Populate dropdown options
  populateRequiredDocumentsDropdown(container, goalIndex);
  
  // Ensure dropdown starts hidden
  dropdown.style.display = 'none';
  
  // Show/hide dropdown
  button.addEventListener('click', function (e) {
    e.preventDefault();
    e.stopPropagation();
    console.log('Documents button clicked');

    // Close other dropdowns first
    document.querySelectorAll('.required-docs-dropdown').forEach(dd => {
      if (dd !== dropdown) dd.style.display = 'none';
    });
    
    // Toggle current dropdown
  const isCurrentlyVisible = dropdown.style.display === 'block';
    dropdown.style.display = isCurrentlyVisible ? 'none' : 'block';

    if (dropdown.style.display === 'block') {
      dropdown.offsetHeight; // Force reflow
    }
  });

  closeBtn.addEventListener('click', function () {
    dropdown.style.display = 'none';
  });
  
  // Clear all selections
  clearAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = false);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Select all
  selectAllBtn.addEventListener('click', function () {
    const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
    checkboxes.forEach(cb => cb.checked = true);
    updateSelectedDocuments(container);
    saveRowFromElement(container.closest('tr'));
  });
  
  // Attach checkbox event listeners
  attachCheckboxListeners(container, goalIndex);
}

// Separate function to attach checkbox listeners (can be called independently)
function attachCheckboxListeners(container, goalIndex) {
  console.log('Attaching checkbox listeners for goalIndex:', goalIndex);
  
  const checkboxes = container.querySelectorAll('.dropdown-content input[type="checkbox"]');
  const dropdown = container.querySelector('.required-docs-dropdown');
  
  checkboxes.forEach(checkbox => {
    // Remove existing listeners to avoid duplicates
    const newCheckbox = checkbox.cloneNode(true);
    checkbox.parentNode.replaceChild(newCheckbox, checkbox);
    
    // Add new listener
    newCheckbox.addEventListener('change', function () {
      console.log('Checkbox changed:', this.value, 'Checked:', this.checked);
      
      // Check if "Other Relevant Certifications" was checked
      if (this.value === 'Other Relevant Certifications' && this.checked) {
        console.log('Opening custom document modal');
  
        // Close the dropdown
        if (dropdown) {
          dropdown.style.display = 'none';
    }
        
        // Open the custom document modal
        if (window.openCustomDocumentModal) {
        window.openCustomDocumentModal(container, goalIndex);
        } else {
      console.error('window.openCustomDocumentModal is not defined');
      }
      } else {
        updateSelectedDocuments(container);
     const row = container.closest('tr');
   if (row && window.saveRowFromElement) {
          saveRowFromElement(row);
        }
      }
    });
  });
}

// Make attachCheckboxListeners globally accessible
window.attachCheckboxListeners = attachCheckboxListeners;

//ADDED BY Elias
// Function to handle "Other Goal" selection
async function handleOtherGoalSelection(selectElement, row) {
  console.log('handleOtherGoalSelection called:', selectElement, row);
  if (window.openCustomGoalModal) {
    window.openCustomGoalModal(selectElement, row);
  } else {
    console.error('window.openCustomGoalModal is not defined');
    alert('Modal is loading. Please try again in a moment.');
    selectElement.value = '';
  }
}

// Make handleOtherGoalSelection globally accessible
window.handleOtherGoalSelection = handleOtherGoalSelection;

// Function to populate dropdown options
function populateGoalDropdown(selectElement) {
  console.log('Populating goal dropdown with:', preferentialGoals);
  // Keep the first "Select Goal" option
  const selectGoalOption = selectElement.querySelector('option[value=""]');
  selectElement.innerHTML = '';
  selectElement.appendChild(selectGoalOption);
  // Add all preferential goals
  Object.entries(preferentialGoals).forEach(([key, value]) => {
    console.log('Adding option:', key, '=', value);
    const option = document.createElement('option');
    option.value = key;
    option.textContent = value;
    selectElement.appendChild(option);
  });
}

// Make populateGoalDropdown globally accessible
window.populateGoalDropdown = populateGoalDropdown;
 
 
// MISSING FUNCTION DEFINITION - Function to save row data from element
async function saveRowFromElement(row) {
  if (!row) {
    console.error('saveRowFromElement: No row provided');
    return;
  }

  try {
    // Get draft key from storage
    const STORAGE_KEY = 'sita_preferential_goals_draft_key';
    const draftKey = getDraftKey(STORAGE_KEY);
    
    // Extract row data
    const goalSelect = row.querySelector('.goal-dropdown');
    const percentageInput = row.querySelector('.percentage-input');
    const pointInput = row.querySelector('.point-input');
    const documentsInput = row.querySelector('.required-documents-input');
    
    // Get existing row ID and draft key from attributes
    const rowId = row.getAttribute('data-pg-id');
    const rowDraftKey = row.getAttribute('data-pg-draftkey') || draftKey;

    // Prepare payload
    const payload = {
      Id: rowId ? parseInt(rowId, 10) : null,
      RfqId: 0,
      PreferentialGoal: goalSelect ? goalSelect.value : '',
      Percentage: percentageInput ? percentageInput.value : '',
      Points: pointInput ? parseFloat(pointInput.value) || 0 : 0,
      RequiredDocuments: documentsInput ? documentsInput.value : '',
      DraftKey: rowDraftKey
    };

    console.log('Saving row data:', payload);

    // Save to API
    const saved = await apiSaveRow(payload);
    
    // Update row attributes with saved data
    if (saved?.id) {
      row.setAttribute('data-pg-id', saved.id);
    }
    if (saved?.draftKey) {
      row.setAttribute('data-pg-draftkey', saved.draftKey);
      setDraftKey(STORAGE_KEY, saved.draftKey);
    }

    console.log('Row saved successfully');
    return saved;

  } catch (error) {
    console.error('Failed to save row data:', error);
    throw error;
  }
}

// componentName: Budget
// elementToRefreshID: budgetTest
function reloadComponent(componentName,elementToRefreshID,event,eventData) {
  console.log("reload component")
  const params = new URLSearchParams({
    name: componentName,
    data: eventData,
  });
  console.log(`/RFQUpdate/ReloadViewComponent?${params}`);
  fetch(`/RFQUpdate/ReloadViewComponent?${params}`, {
    method: 'GET'
  })
    .then(response => response.text())
    .then(html => {
      document.getElementById(elementToRefreshID).innerHTML = html;
      completeLoading();
      event.preventDefault();
    })
    .catch(error => console.error('Error:', error));
}
function startLoading() {
  let loading = document.getElementById("component-loading");
  loading.style = "display: block;"
}
function completeLoading() {
  let loading = document.getElementById("component-loading");
  loading.style = "display: none;"
}
function updateAllSubscribers(subscribers,event,eventData) {
  JSON.parse(subscribers).forEach(subscriber => {
    console.log(subscriber.subComponent);
    console.log(subscriber.subElement);
    startLoading();
    reloadComponent(subscriber.subComponent, subscriber.subElement, event, eventData);
  })
}
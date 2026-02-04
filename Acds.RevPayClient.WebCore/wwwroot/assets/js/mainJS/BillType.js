document.addEventListener('DOMContentLoaded', function() {
    const apiUrl = '/EbsRcm/GetBilltypes';

    function populateBillTypes() {
        fetch(apiUrl, {
            method: 'GET'
            
        })
        .then(response => {
            console.log('Response status:', response.status);
            console.log('Response headers:', response.headers);
            if (!response.ok) {
                throw new Error('Network response was not ok: ' + response.statusText);
            }
            return response.json();
        })
        .then(data => {
            console.log('API response data:', data);
            const billTypeSelect = document.getElementById('billtype');
            billTypeSelect.innerHTML = ''; // Clear existing options

            for (let i = 0; i < data.length; i++) {
                const option = document.createElement('option');
                // option.value = data[i].id;  // Use a unique identifier from the API response
                option.textContent = data[i].type;  // Use a meaningful text from the API response
                billTypeSelect.appendChild(option);
            }
            

            console.log('Bill types loaded successfully!');
        })
        .catch(error => {
            console.error('There was a problem with the fetch operation:', error);
            alert('Error fetching bill types. Please try again later.');
        });
    }

    populateBillTypes();
});

document.addEventListener('DOMContentLoaded', function() {
    const apiUrl = '/EbsRcm/GetRevenueCodes?agencyCode=';
    console.log(apiUrl);


    function populateRevenueCodes(agencyCode) {
        let result = agencyCode.split(" ");
        var code = result[0];
        fetch(apiUrl + code, { method: 'GET' })
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok: ' + response.statusText);
                }
                return response.json();
            })
            .then(data => {
                const revenueCodeSelect = document.getElementById('revenue');
                revenueCodeSelect.innerHTML = '<option value="" disabled selected>Select your Revenue code</option>'; // Clear existing options

                data.forEach(item => {
                    const option = document.createElement('option');
                    option.value = item.agencyOrcRevName;
                    option.textContent = item.agencyOrcRevName;
                    revenueCodeSelect.appendChild(option);
                });

                console.log('Revenue codes loaded successfully!');
            })
            .catch(error => {
                console.error('There was a problem with the fetch operation:', error);
                alert('Error fetching revenue codes. Please try again later.');
            });


     
    }

    const agencyCodeList = document.getElementById('agency');
    //populate revenue list
    agencyCodeList.addEventListener('change', (e) => {
        
        populateRevenueCodes(e.target.value);
    });

    const revenueInput = document.getElementById('revenueSearch');
    const revenueList = document.getElementById('revenue');
    const dropdownContent = document.querySelector('.custom-revenue-dropdown-content');

    revenueInput.addEventListener('input', (e) => {
        const revenueTerm = e.target.value.toLowerCase();
        const options = revenueList.children;
        let visibleCount = 0;

        for (let i = 0; i < options.length; i++) {
            const option = options[i];
            const optionText = option.textContent.toLowerCase();

            if (optionText.includes(revenueTerm)) {
                option.classList.remove('hidden');
                visibleCount++;
            } else {
                option.classList.add('hidden');
            }
        }

        revenueList.size = visibleCount > 0 ? visibleCount : 1; // Adjust size based on visible options
        dropdownContent.classList.add('show'); // Ensure dropdown is visible
    });

    revenueList.addEventListener('change', (e) => {
        revenueInput.value = e.target.value;
        revenueInput.dispatchEvent(new Event('input'));
        dropdownContent.classList.remove('show');
        revenueList.size = 1; // Collapse the dropdown after selection
    });

    revenueInput.addEventListener('focus', () => {
        dropdownContent.classList.add('show');
    });

    document.addEventListener('click', (e) => {
        if (!dropdownContent.contains(e.target) && e.target !== revenueInput) {
            dropdownContent.classList.remove('show');
            revenueList.size = 1; // Collapse the dropdown when clicking outside
        }
    });

});

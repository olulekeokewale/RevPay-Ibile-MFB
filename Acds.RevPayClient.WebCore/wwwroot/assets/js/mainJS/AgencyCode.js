

document.addEventListener('DOMContentLoaded', function() {
    const apiUrl = '/EbsRcm/GetAgencyCode';

    function populateAgencyCode() {
        fetch(apiUrl, { method: 'GET' })
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok: ' + response.statusText);
                }
                return response.json();
            })
            .then(data => {
                const agencyCodeSelect = document.getElementById('agency');
                agencyCodeSelect.innerHTML ='<option value="" disabled selected>Select your agency code</option>'; // Clear existing options

                data.forEach(item => {
                    const option = document.createElement('option');
                    option.value = item.agencyOrcFullName;
                    option.textContent = item.agencyOrcFullName;
                    agencyCodeSelect.appendChild(option);
                });

                console.log('Agency codes loaded successfully!');
            })
            .catch(error => {
                console.error('There was a problem with the fetch operation:', error);
                alert('Error fetching agency codes. Please try again later.');
            });
    }


    populateAgencyCode();


    const agencyInput = document.getElementById('agencySearch');
    const agencyList = document.getElementById('agency');
    const dropdownContent = document.querySelector('.custom-dropdown-content');

    agencyInput.addEventListener('input', (e) => {
        const agencyTerm = e.target.value.toLowerCase();
        const options = agencyList.children;
        let visibleCount = 0;

        for (let i = 0; i < options.length; i++) {
            const option = options[i];
            const optionText = option.textContent.toLowerCase();

            if (optionText.includes(agencyTerm)) {
                option.classList.remove('hidden');
                visibleCount++;
            } else {
                option.classList.add('hidden');
            }
        }

        agencyList.size = visibleCount > 0 ? visibleCount : 1; // Adjust size based on visible options
        dropdownContent.classList.add('show'); // Ensure dropdown is visible
    });

    agencyList.addEventListener('change', (e) => {
        agencyInput.value = e.target.value;
        agencyInput.dispatchEvent(new Event('input'));
        dropdownContent.classList.remove('show');
        agencyList.size = 1; // Collapse the dropdown after selection
    });

    agencyInput.addEventListener('focus', () => {
        dropdownContent.classList.add('show');
    });

    document.addEventListener('click', (e) => {
        if (!dropdownContent.contains(e.target) && e.target !== agencyInput) {
            dropdownContent.classList.remove('show');
            agencyList.size = 1; // Collapse the dropdown when clicking outside
        }
    });
});

  
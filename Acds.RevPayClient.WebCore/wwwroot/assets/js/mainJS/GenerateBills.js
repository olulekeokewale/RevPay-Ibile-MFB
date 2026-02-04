

document.addEventListener('DOMContentLoaded', function () {
   // 

    //
    const billGenForm = document.getElementById('bill-generation-form');
    const generateNewBill = document.getElementById('generateNewBill');

    function validateForm() {
        const name = document.getElementById('name').value;
        const email = document.getElementById('email').value;
        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (name === "") {
            alert("Name is required");
            return false;
        }

        if (email === "") {
            alert("Email is required");
            return false;
        }

        if (!emailPattern.test(email)) {
            alert("Invalid email address");
            return false;
        }

        return true;
    }

    generateNewBill.addEventListener('click', (e) => {
        const action = billGenForm.getAttribute('action');
        const formData = new FormData(billGenForm);

        const urlParams = new URLSearchParams(window.location.search);

        e.preventDefault(); // Prevent form from submitting
        //const name = formData.get('name');
        //const email = formData.get('email');
        var jsonData = {
            "PayerId": urlParams.get('number'),
            "AgencyCode": formData.get('agency'),
            "RevenueCode": formData.get('revenue'),
            "Amount": formData.get('Amount'),
            "AppliedDate": formData.get('AppliedDate'),
            "Currency": formData.get('currency'),
            "BillType": formData.get('billType'),
        };

        fetch(action, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json'
            },
            body: JSON.stringify(jsonData)  
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error('Network response was not ok: ' + response.statusText);
                }
                return response.json();
            })
            .then(data => {  
                console.log(data);
                if (data.status = "Success") {

                    const billGenUrl = '/confirmbill'
                     
                    const apiUrl = `${billGenUrl}?billRefNo=${data.billReferenceNo }`;
                    // similar behavior as an HTTP redirect
                    window.location.replace(apiUrl);


                } 
                else
                {
                    Swal.fire({
                        title: 'Custom Alert',
                        text: 'You clicked the button',
                        icon: 'info',
                        confirmButtonText: 'OK'
                    });
                }
            })
            .catch(error =>
            {
                console.error('There was a problem with the fetch operation:', error);
                alert('Validating Payer Failed. Please try again later.');
            });


    });

    billGenForm.addEventListener('submit', function (event) {
       
        //{
        //    method: 'POST',
        //        headers: {
        //        'Content-Type': 'application/x-www-form-urlencoded'
        //    },
        //    body: urlEncodedData
        //}
      
        //if (!validateForm()) {
        //    
        //}
    });

  
});

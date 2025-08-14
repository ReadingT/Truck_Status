const datapie = {
    labels: [
        'on process',
        'finish',
        'delay'
    ],
    datasets: [{
        label: 'delivery status',
        data: [35, 52, 13],
        backgroundColor: [
            'rgb(255, 205, 86)',
            'rgb(86, 205, 86)',
            'rgb(255, 99, 132)'
        ],
        hoverOffset: 4
    }]
};
const configpie = {
    type: 'doughnut',
    data: datapie,
    options: {
        responsive: true,

        plugins: {
            datalabels: {
                formatter: (value, ctx) => {
                    const total = ctx.chart.data.datasets[0].data.reduce((a, b) => a + b, 0);
                    return ((value / total) * 100) + '%'; // Show percentage
                },
                color: '#000',
                font: {
                    size: 14
                }
            },
            title: {
                display: true,
                text: 'Summary delivery status',
                font: {
                    size: 22 // Adjust this value for font size
                }
            },
            legend: {
                position: 'bottom'

            }
        },


    }, plugins: [ChartDataLabels]
};
const ctxpie = document.getElementById('Chartpie');
const Chartpie = new Chart(ctxpie, configpie);


const ctx = document.getElementById('Chartline').getContext('2d');
const myChart = new Chart(ctx, {
    type: 'bar',
    data: {
        labels: [
            '08:01-09:00','09:01-10:00'	,'10:01-11:00'	,'11:01-12:00'	,'12:01-13:00'	,'13:01-14:00'	,'14:01-15:00'	,
            '15:01-16:00'	,'16:01-17:00'	,'17:01-18:00'	,'18:01-19:00'	,'19:01-20:00'	,'20:01-21:00'	,'21:01-22:00'	,
            '22:01-23:00'	,'23:01-24:00'	,'24:01-00:00'	,'01:01-02:00'	,'02:01-03:00'	,'03:01-04:00'	,
            '04:01-05:00'	,'05:01-06:00'	,'06:01-07:00'	,'07:01-08:00'	
        ],
        datasets: [
            {
                label: 'PLAN',
                data: [12, 19, 3, 5, 2, 9, 7, 8, 6, 10, 4, 5, 3,0,1],
                backgroundColor: 'rgba(75, 192, 192, 0.6)'
            },
            {
                label: 'ACTUAL',
                data: [8, 11, 7, 6, 3, 4, 5, 9, 8, 6, 7, 5, 4],
                backgroundColor: 'rgba(153, 102, 255, 0.6)'
            }
        ]
    },
    options: {
        responsive: true,
        plugins: {
            datalabels: {
                display: true,
                anchor: 'end',
                align: 'top', // Places the label at the top
                formatter: function(value) {
                    return value; // Shows the value directly
                },
                font: {
                    // size: 12, // Adjust font size as needed
                    weight: 'bold',
                }
            },
            title: {
                display: true,
                text: 'Delivery status in each delivery time',
                font: {
                    // size: 22 // Adjust this value for font size
                }
            },
            legend: {
                position: 'top',
                align: 'end',
                labels: {
                    padding: 10 // Adjust this value to increase spacing
                }
            }
        },
        scales: {
                
            x: {
                title: {
                    display: false,
                    text: 'Main Title of the Chart'
                },
                ticks: {
                    maxRotation: 90,
                    minRotation: 90
                }
            },
            y: {
                beginAtZero: true
            }
        }
    },
    plugins: [ChartDataLabels]
});
function generateRandomArray() {
    let array = [];
    let sum = 100;
  
    // Generate 3 random integers between 1 and the remaining sum
    for (let i = 0; i < 3; i++) {
      let randomNum = Math.floor(Math.random() * (sum - (3 - i)) + 1); // Ensure space for remaining numbers
      array.push(randomNum);
      sum -= randomNum;
    }
  
    // Add the last number to make the sum 100
    array.push(sum);
  
    return array;
  }
  
  //new bootstrap.Modal(document.getElementById('ModalINFO')).show();

// setInterval(() => {
//     const array1 = Array.from({ length: 24 }, () => Math.floor(Math.random() * 10+10)); // Numbers 0-20
//     const array2 = array1.map(num => num - Math.floor(Math.random() * 10)); // Add random value between 0-10
//     myChart.data.datasets[0].data = array2;
//     myChart.data.datasets[1].data = array1;
//     myChart.update();
//     myChartpie.data.datasets[0].data = generateRandomArray();
//     myChartpie.update();
//   }, 5000);

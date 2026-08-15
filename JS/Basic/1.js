// Get the current date and time
// 获取当前日期和时间
var today = new Date();

// Get the day of the week (0-6, where 0 is Sunday and 6 is Saturday)
// 获取一周中的某一天（0-6，其中0是星期日，6是星期六）
var day = today.getDay();

// Array of day names
// 日期名称数组
var daylist = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

// Display the current day
// 显示当前日期
console.log("Today is: " + daylist[day] + ".");

// Get the current hour, minute, and second
// 获取当前小时、分钟和秒
var hour = today.getHours();
var minute = today.getMinutes();
var second = today.getSeconds();

// Determine if it's AM or PM
// 确定是上午还是下午
var prepand = (hour >= 12) ? " PM " : " AM ";

// Convert 24-hour format to 12-hour format
// 将24小时制转换为12小时制
hour = (hour >= 12) ? hour - 12 : hour;

// Check for special cases when hour is 0
// 检查小时为0时的特殊情况
if (hour === 0 && prepand === ' PM ') {
  if (minute === 0 && second === 0) {
    hour = 12;
    prepand = ' Noon';
  } else {
    hour = 12;
    prepand = ' PM';
  }
}

// Check for special cases when hour is 0
// 检查小时为0时的特殊情况
if (hour === 0 && prepand === ' AM ') {
  if (minute === 0 && second === 0) {
    hour = 12;
    prepand = ' Midnight';
  } else {
    hour = 12;
    prepand = ' AM';
  }
}

// Display the current time
console.log("Current Time: " + hour + prepand + " : " + minute + " : " + second); 

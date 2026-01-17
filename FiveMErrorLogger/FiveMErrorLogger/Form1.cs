// Importing necessary system libraries
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

// Defining the namespace for the application
namespace FiveMErrorLogger
{
    // Declaring a partial class Form1 that inherits from Form
    public partial class Form1 : Form
    {

        // Array of modules where errors can originate
        private string[] errorSources = { "UI", "Database", "Networking", "Scripting", "VoiceChat" };

        // Array to track number of errors from each source
        private int[] errorCounts = new int[5];

        // Declaring a boolean variable to track whether logging is active
        private bool isLogging = false;

        // Creating an instance of the Random class to generate random numbers
        private Random random = new Random();

        // Declaring a thread variable to handle the logging process
        private Thread logThread;

        // Constructor for Form1, initializes the UI components
        public Form1()
        {
            // Loads all UI components that are defined in the Form Designer
            InitializeComponent();

            // Fills the ComboBox with values from the errorSources array
            cmbErrorSource.Items.AddRange(errorSources);

            // Attaches an event handler that runs when a different error source is selected
            cmbErrorSource.SelectedIndexChanged += CmbErrorSource_SelectedIndexChanged;

            // Setting ListBox to use custom drawing for color coding
            lstErrorLogs.DrawMode = DrawMode.OwnerDrawFixed;

            // Subscribing to the DrawItem event to customize text color
            lstErrorLogs.DrawItem += new DrawItemEventHandler(lstErrorLogs_DrawItem);
        }

        // Runs when the user selects a different error source in the ComboBox
        private void CmbErrorSource_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Gets the index of the selected error source
            int index = cmbErrorSource.SelectedIndex;

            // Updates the label to show the current error count for the selected source
            lblErrorCount.Text = $"Error Count: {errorCounts[index]}";
        }

        // Handling the event when the "Start Logging" button is clicked
        private void btnStartLogging_Click(object sender, EventArgs e)
        {
            // Checking if logging is not already running
            if (!isLogging)
            {
                // Setting the logging state to active
                isLogging = true;

                // Updating the status label to indicate that logging has started
                lblStatus.Text = "Logging Errors...";

                // Creating a new thread to run the GenerateLogs method
                logThread = new Thread(GenerateLogs);

                // Starting the logging thread
                logThread.Start();
            }
        }

        // Handling the event when the "Stop Logging" button is clicked
        private void btnStopLogging_Click(object sender, EventArgs e)
        {
            // Checking if logging is currently active
            if (isLogging)
            {
                // Setting the logging state to inactive
                isLogging = false;

                // Updating the status label to indicate that logging has stopped
                lblStatus.Text = "Logging Stopped";
            }
        }
        // Handling the event when the "Save Logs" button is clicked
        private void btnSaveLogs_Click(object sender, EventArgs e)
        {
            // Tries to write all log entries to a text file
            try
            {
                // Writes each item from the ListBox to the file
                File.WriteAllLines("error_logs.txt", lstErrorLogs.Items.Cast<string>());
                // Shows a message box confirming success
                MessageBox.Show("Logs saved successfully.");
            }
            // Handles any error during the save operation
            catch (Exception ex)
            {
                // Shows a message box with the error message
                MessageBox.Show($"Error saving logs: {ex.Message}");
            }
        }
        // Handling the event when the "Load Logs" button is clicked
        private void btnLoadLogs_Click(object sender, EventArgs e)
        {
            // Tries to read from the log file
            try
            {
                // Checks if the log file exists
                if (File.Exists("error_logs.txt"))
                {
                    // Clears current logs from the ListBox
                    lstErrorLogs.Items.Clear();
                    // Adds each line from the file to the ListBox
                    foreach (var line in File.ReadAllLines("error_logs.txt"))
                        lstErrorLogs.Items.Add(line);
                }
                // If the file doesn't exist, inform the user
                else
                {
                    MessageBox.Show("No saved logs found.");
                }
            }
            // Catches any exceptions during file read
            catch (Exception ex)
            {
                // Displays error message to the user
                MessageBox.Show($"Error loading logs: {ex.Message}");
            }
        }
        // Handling the event when the "Open Summary" button is clicked
        private void btnOpenSummary_Click(object sender, EventArgs e)
        {
            // Creates a new instance of the summary form
            Form2 summary = new Form2(errorCounts, errorSources);
            // Opens the summary form
            summary.Show();
        }
        // Runs a loop to continuously generate error logs while logging is active
        private void GenerateLogs()
        {
            // Continues looping as long as logging is enabled
            while (isLogging)
            {
                try
                {
                    // Generates a random error message
                    string errorLog = GenerateRandomError();

                    // Randomly selects an error source index from the array
                    int sourceIndex = random.Next(errorSources.Length);

                    // Gets the name of the error source
                    string source = errorSources[sourceIndex];

                    // Invokes code on the UI thread to safely update controls
                    Invoke(new Action(() =>
                    {
                        // Increments the error count for the selected source
                        errorCounts[sourceIndex]++;

                        // Inserts the new error log into the ListBox with a timestamp and source
                        lstErrorLogs.Items.Insert(0, $"{DateTime.Now} [{source}]: {errorLog}");

                        // Updates the label if the user has selected the current source in the ComboBox
                        if (cmbErrorSource.SelectedIndex == sourceIndex)
                        {
                            lblErrorCount.Text = $"Error Count: {errorCounts[sourceIndex]}";
                        }
                    }));
                }
                // Catches a known invalid operation and logs it as an "ERROR"
                catch (InvalidOperationException ex)
                {
                    // Randomly selects an error source for the exception
                    int sourceIndex = random.Next(errorSources.Length);
                    string source = errorSources[sourceIndex];

                    // Invokes code on the UI thread to log the error and update UI
                    Invoke(new Action(() =>
                    {
                        // Increments the error count for the selected source
                        errorCounts[sourceIndex]++;

                        // Inserts the exception message with "ERROR" label into the ListBox
                        lstErrorLogs.Items.Insert(0, $"{DateTime.Now} [{source}]: ERROR - {ex.Message}");

                        // Updates the label if the selected ComboBox item matches the source
                        if (cmbErrorSource.SelectedIndex == sourceIndex)
                        {
                            lblErrorCount.Text = $"Error Count: {errorCounts[sourceIndex]}";
                        }
                    }));
                }
                // Catches any other unexpected exception and logs it as a "CRITICAL ERROR"
                catch (Exception ex)
                {
                    // Randomly selects an error source for the exception
                    int sourceIndex = random.Next(errorSources.Length);
                    string source = errorSources[sourceIndex];

                    // Invokes code on the UI thread to log the critical error and update UI
                    Invoke(new Action(() =>
                    {
                        // Increments the error count for the selected source
                        errorCounts[sourceIndex]++;

                        // Inserts the exception message with "CRITICAL ERROR" label into the ListBox
                        lstErrorLogs.Items.Insert(0, $"{DateTime.Now} [{source}]: CRITICAL ERROR - {ex.Message}");

                        // Updates the label if the selected ComboBox item matches the source
                        if (cmbErrorSource.SelectedIndex == sourceIndex)
                        {
                            lblErrorCount.Text = $"Error Count: {errorCounts[sourceIndex]}";
                        }
                        if (errorCounts.Sum() > 50)
                        {
                            // Changes status label to red warning text if too many errors
                            lblStatus.ForeColor = Color.Red;
                            lblStatus.Text = "High volume of errors detected!";
                        }
                    }));

                }

                // Pauses for 2 seconds before generating the next log entry
                Thread.Sleep(2000);
            }
        }

        // Generating a random error message from a predefined list
        private string GenerateRandomError()
        {
            // Creating a list of predefined error messages
            List<string> errors = new List<string>
            {
                "Failed to load FiveM resource.",
                "Database connection lost.",
                "Player sync error detected.",
                "Script runtime error in ox_lib.",
                "Timeout during client handshake.",
                "Failed to fetch player data from server.",
                "Anti-cheat system detected unusual activity.",
                "Memory leak detected in client script.",
                "Vehicle sync issue – players seeing duplicates.",
                "Weapons database failed to load.",
                "Error parsing configuration file.",
                "Network latency exceeded safe threshold.",
                "Streaming asset failed to load – missing dependency.",
                "Client crash due to invalid model ID.",
                "Unexpected disconnection from game server.",
                "Database query timeout while fetching inventory.",
                "Mission objective not updating – script failure.",
                "Voice chat module failed to initialize.",
                "Server tick rate dropped below recommended level.",
                "HUD failed to load properly – missing element.",
                "Invalid spawn location detected – resetting position.",
                "Weather sync failure – reverting to default.",
                "Player customization file failed to apply.",
                "Keybind conflicts detected – resetting defaults.",
                "Error in vehicle handling data – physics mismatch."
            };

            // Generating a random number between 1 and 6
            int errorType = random.Next(1, 7);

            // Throwing an InvalidOperationException if the number is 1 (Orange "ERROR")
            if (errorType == 1)
            {
                throw new InvalidOperationException("UI refresh failure. Data not updated correctly.");
            }

            // Throwing a general Exception if the number is 2 (Red "CRITICAL ERROR")
            if (errorType == 2)
            {
                throw new Exception("Critical system failure. Immediate restart required.");
            }

            // Returning a randomly selected error message from the list
            return errors[random.Next(errors.Count)];
        }

        // Handling the event for customizing text colors in the ListBox
        private void lstErrorLogs_DrawItem(object sender, DrawItemEventArgs e)
        {
            // Checking if the index is valid
            if (e.Index < 0) return;

            // Retrieving the error message from the ListBox
            string errorText = lstErrorLogs.Items[e.Index].ToString();

            // Declaring a variable to store the text color
            Color textColor;

            // Setting text color to red if the message contains "CRITICAL ERROR"
            if (errorText.Contains("CRITICAL ERROR"))
            {
                textColor = Color.Red;
            }
            // Setting text color to orange if the message contains "ERROR"
            else if (errorText.Contains("ERROR"))
            {
                textColor = Color.Orange;
            }
            // Setting text color to black for normal messages
            else
            {
                textColor = Color.Black;
            }

            // Drawing the background of the ListBox item
            e.DrawBackground();

            // Drawing the text using the selected color
            using (Brush brush = new SolidBrush(textColor))
            {
                e.Graphics.DrawString(errorText, e.Font, brush, e.Bounds);
            }

            // Drawing the focus rectangle around the text item
            e.DrawFocusRectangle();
        }
    }
}

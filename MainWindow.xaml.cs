using System;
using System.Text;
using System.Windows;

namespace Student_Score
{
    /// <summary>
    /// Managing student names, assignment scores, navigation,
    /// and displaying calculated results.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Limiting the maximum number of students
        /// </summary>
        private const int MaxStudents = 10; // max students allowed

        /// <summary>
        /// Limiting the maximum number of assignments
        /// </summary>
        private const int MaxAssignments = 99; // max assignments allowed

        /// <summary>
        /// Storing the total number of students entered
        /// </summary>
        private int _numStudents; // this holds how many students the user entered

        /// <summary>
        /// Storing the total number of assignments entered.
        /// </summary>
        private int _numAssignments; // this holds how many assignments the user entered

        /// <summary>
        /// Tracking the currently selected student.
        /// </summary>
        private int _currentStudentIndex; // this keeps track of which student we are on

        /// <summary>
        /// Indicating whether valid counts have been submitted
        /// </summary>
        private bool _countsSubmitted; // this prevents using the app too early

        /// <summary>Holding student names using a one-dimensional array
        /// </summary>
        private string[] _studentNames = Array.Empty<string>(); // stores student names

        /// <summary>
        /// Holding assignment scores using a two-dimensional array
        /// </summary>
        private double[,] _scores = new double[0, 0]; // stores scores for each student and assignment

        /// <summary>
        /// Initializing the window and resetting the program state.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            ResetProgramState(); // starting the program in a clean state
        }

        /// <summary>
        /// Validating student and assignment counts, creating arrays,
        /// and enabling the rest of the form.
        /// </summary>
        private void btnSubmitCounts_Click(object sender, RoutedEventArgs e)
        {
            ClearErrorLabels(); // removing old error messages

            // checking if the number of students is valid
            if (!int.TryParse(txtNumStudents.Text, out int students) ||
                students < 1 || students > MaxStudents)
            {
                lblStudentsError.Text = "Please Enter 1-10";
                lblStudentsError.Visibility = Visibility.Visible;
                return; // stopping if input is invalid
            }

            // checking if the number of assignments is valid
            if (!int.TryParse(txtNumAssignments.Text, out int assignments) ||
                assignments < 1 || assignments > MaxAssignments)
            {
                lblAssignmentsError.Text = "Please Enter 1-99";
                lblAssignmentsError.Visibility = Visibility.Visible;
                return;
            }

            _numStudents = students;
            _numAssignments = assignments;

            // creating arrays based on user input
            _studentNames = new string[_numStudents];
            _scores = new double[_numStudents, _numAssignments];

            // setting default names and scores
            for (int s = 0; s < _numStudents; s++)
            {
                _studentNames[s] = $"Student #{s + 1}"; // starting from Student #1
                for (int a = 0; a < _numAssignments; a++)
                    _scores[s, a] = 0; // default score is zero
            }

            _currentStudentIndex = 0; //starting with the first student
            _countsSubmitted = true;  //now the rest of the app can be used

            // updating label so it shows correct assignment range
            lblEnterAssignment.Text = $"Enter Assignment Number (1-{_numAssignments})";

            SetEditingEnabled(true);  // enabling navigation and input sections
            RefreshStudentDisplay();  // showing first student info
        }

        /// <summary>
        /// Resetting the program back to its initial state.
        /// </summary>
        private void btnResetScores_Click(object sender, RoutedEventArgs e)
        {
            ResetProgramState(); // clearing everything and starting over
        }
        /// <summary>
        /// Moving to the first student in the list.
        /// </summary>
        private void btnFirst_Click(object sender, RoutedEventArgs e)
        {
            if (!_countsSubmitted) return; // blocking navigation if counts not entered

            _currentStudentIndex = 0;
            RefreshStudentDisplay(); // updating display
        }

        /// <summary>
        /// Moving to the previous student when available.
        /// </summary>
        private void btnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (!_countsSubmitted) return;

            if (_currentStudentIndex > 0)
            {
                _currentStudentIndex--; // moving backward
                RefreshStudentDisplay();
            }
        }
        /// <summary>
        /// Moving to the next student when available.
        /// </summary>
        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            if (!_countsSubmitted) return;

            if (_currentStudentIndex < _numStudents - 1)
            {
                _currentStudentIndex++; // moving forward
                RefreshStudentDisplay();
            }
        }

        /// <summary>
        /// Moving to the last student in the list.
        /// </summary>
        private void btnLast_Click(object sender, RoutedEventArgs e)
        {
            if (!_countsSubmitted) return;

            _currentStudentIndex = _numStudents - 1;
            RefreshStudentDisplay();
        }
        /// <summary>
        /// Saving the name for the currently selected student.
        /// </summary>
        private void btnSaveName_Click(object sender, RoutedEventArgs e)
        {
            if (!_countsSubmitted) return;

            string name = (txtStudentName.Text ?? "").Trim();

            // using default name if textbox is empty
            if (name.Length == 0)
                name = $"Student #{_currentStudentIndex + 1}";

            _studentNames[_currentStudentIndex] = name; // saving name
            RefreshStudentDisplay();
        }
        /// <summary>
        /// Validating and saving an assignment score for the current student.
        /// </summary>
        private void btnSaveScore_Click(object sender, RoutedEventArgs e)
        {
            if (!_countsSubmitted) return; // making sure setup is done first

            ClearErrorLabels(); // clearing old error messages

            // checking assignment number range
            if (!int.TryParse(txtAssignmentNumber.Text, out int assignmentNum) ||
                assignmentNum < 1 || assignmentNum > _numAssignments)
            {
                lblAssignNumError.Text = $"Enter 1-{_numAssignments}";
                lblAssignNumError.Visibility = Visibility.Visible;
                return;
            }

            // checking score range
            if (!double.TryParse(txtAssignmentScore.Text, out double score) ||
                score < 0 || score > 100)
            {
                lblScoreError.Text = "Enter 0-100";
                lblScoreError.Visibility = Visibility.Visible;
                return;
            }

            // saving score for the selected student and assignment
            _scores[_currentStudentIndex, assignmentNum - 1] = score;

            // clearing inputs after saving
            txtAssignmentNumber.Text = "";
            txtAssignmentScore.Text = "";
        }
        /// <summary>
        /// Displaying all students with their scores, averages, and letter grades.
        /// </summary>
        private void btnDisplayScores_Click(object sender, RoutedEventArgs e)
        {
            if (!_countsSubmitted) return; // preventing display too early

            var sb = new StringBuilder(); // building output text

            // creating header row
            sb.Append("STUDENT\t");
            for (int a = 1; a <= _numAssignments; a++)
                sb.Append($"#{a}\t");
            sb.Append("AVG\tGRADE\n");

            // looping through each student
            for (int s = 0; s < _numStudents; s++)
            {
                sb.Append(_studentNames[s]).Append('\t');

                double total = 0; // used to calculate average
                for (int a = 0; a < _numAssignments; a++)
                {
                    total += _scores[s, a];
                    sb.Append(_scores[s, a].ToString("0")).Append('\t');
                }

                double avg = total / _numAssignments; // calculating average
                sb.Append(avg.ToString("0.0")).Append('\t');
                sb.Append(GetLetterGrade(avg)); // converting to letter grade

                sb.AppendLine();
            }

            txtOutput.Text = sb.ToString(); // showing results on screen
        }
        /// <summary>
        /// Updating the displayed student information and navigation state.
        /// </summary>
        private void RefreshStudentDisplay()
        {
            lblStudentNumber.Text = $"Student #{_currentStudentIndex + 1}:";
            txtStudentName.Text = _studentNames[_currentStudentIndex];

            // enabling/disabling buttons to avoid going out of bounds
            btnFirst.IsEnabled = _currentStudentIndex != 0;
            btnPrev.IsEnabled = _currentStudentIndex != 0;
            btnNext.IsEnabled = _currentStudentIndex != _numStudents - 1;
            btnLast.IsEnabled = _currentStudentIndex != _numStudents - 1;
        }
        /// <summary>
        /// Enabling or disabling sections based on program state.
        /// </summary>
        private void SetEditingEnabled(bool enabled)
        {
            grpNavigator.IsEnabled = enabled;
            grpStudentName.IsEnabled = enabled;
            grpScores.IsEnabled = enabled;

            btnDisplayScores.IsEnabled = enabled;
            btnResetScores.IsEnabled = enabled;
        }

        /// <summary>
        /// Clearing and hiding all error messages.
        /// </summary>
        private void ClearErrorLabels()
        {
            lblStudentsError.Visibility = Visibility.Collapsed;
            lblAssignmentsError.Visibility = Visibility.Collapsed;
            lblAssignNumError.Visibility = Visibility.Collapsed;
            lblScoreError.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Converting an average score into a letter grade.
        /// </summary>
        private string GetLetterGrade(double avg)
        {
            if (avg >= 93) return "A";
            if (avg >= 90) return "A-";

            if (avg >= 87) return "B+";
            if (avg >= 83) return "B";
            if (avg >= 80) return "B-";

            if (avg >= 77) return "C+";
            if (avg >= 73) return "C";
            if (avg >= 70) return "C-";

            if (avg >= 67) return "D+";
            if (avg >= 63) return "D";
            if (avg >= 60) return "D-";

            return "E";
        }

        /// <summary>
        /// Resetting variables, arrays, controls, and error messages.
        /// </summary>
        private void ResetProgramState()
        {
            _countsSubmitted = false;
            _numStudents = 0;
            _numAssignments = 0;
            _currentStudentIndex = 0;

            _studentNames = Array.Empty<string>();
            _scores = new double[0, 0];

            txtNumStudents.Text = "";
            txtNumAssignments.Text = "";
            txtStudentName.Text = "";
            txtAssignmentNumber.Text = "";
            txtAssignmentScore.Text = "";
            txtOutput.Text = "";

            lblStudentNumber.Text = "Student #1:";
            lblEnterAssignment.Text = "Enter Assignment Number (1-X)";

            ClearErrorLabels();
            SetEditingEnabled(false);
        }
    }
}

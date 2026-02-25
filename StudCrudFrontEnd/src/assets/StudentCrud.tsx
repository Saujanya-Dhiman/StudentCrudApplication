// Student Crud --------
import { useEffect, useState } from "react";
import axios from "axios";

function StudentCrud() {

    const backendUrl = "https://localhost:7243/api/Students";


    const [students, setStudents] = useState([]);


    const [student, setStudent] = useState({
        studentId: 0,
        studentName: "",
        studentAge: "",
        studentCourse: ""
    });


    useEffect(() => {
        getStudents();
    }, []);


    const getStudents = async () => {
        try {
            const response = await axios.get(`${backendUrl}/GetAll`);
            setStudents(response.data.data);
        } catch (error) {
            console.log("Error fetching data", error);
        }
    };


    const handleChange = (e) => {
        setStudent({
            ...student,
            [e.target.name]: e.target.value
        });
    };


    const handleSubmit = async (e) => {
        e.preventDefault();


        if (
            student.studentName.trim() === "" ||
            student.studentAge === "" ||
            student.studentCourse.trim() === ""
        ) {
            alert("Please fill all fields!");
            return;
        }

        try {
            if (student.studentId === 0) {
                await axios.post(`${backendUrl}/Create`, student);
                alert("Student Saved!");
            } else {
                await axios.put(
                    `${backendUrl}/Update/${student.studentId}`,
                    student
                );
                alert("Student Updated!");
            }

            clearForm();
            getStudents();
        } catch (error) {
            console.log("Error saving data", error);
        }
    };

    const editStudent = (data) => {
        setStudent(data);
    };


    const deleteStudent = async (id) => {
        await axios.delete(`${backendUrl}/Delete/${id}`);
        alert("Student Deleted!");
        getStudents();
    };


    const clearForm = () => {
        setStudent({
            studentId: 0,
            studentName: "",
            studentAge: "",
            studentCourse: ""
        });
    };

    return (
        <div style={{ padding: "20px" }}>
            <h2>Student CRUD</h2>
            <form onSubmit={handleSubmit}>
                Student Name <br/>
                <input
                    type="text"
                    name="studentName"
                    placeholder="Enter FullName"
                    value={student.studentName}
                    onChange={handleChange}
                />
                <br /><br />
                Student Age <br/>
                <input
                    type="number"
                    name="studentAge"
                    placeholder="Enter Age"
                    value={student.studentAge}
                    onChange={handleChange}
                />
                <br /><br />
                Student Course <br/>
                <input
                    type="text"
                    name="studentCourse"
                    placeholder="Enter Course"
                    value={student.studentCourse}
                    onChange={handleChange}
                />
                <br /><br />

                <button type="submit">
                    {student.studentId === 0 ? "Save" : "Update"}
                </button>

                <button
                    type="button"
                    onClick={clearForm}
                    style={{ marginLeft: "10px" }}
                >
                    Clear
                </button>
            </form>

            <hr />


            <h3>Students Details</h3>

            <table border="1" cellPadding="10">
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Age</th>
                        <th>Course</th>
                        <th>Action</th>
                    </tr>
                </thead>
                <tbody>
                    {students.map((item) => (
                        <tr key={item.studentId}>
                            <td>{item.studentName}</td>
                            <td>{item.studentAge}</td>
                            <td>{item.studentCourse}</td>
                            <td>
                                <button onClick={() => editStudent(item)}>
                                    Edit
                                </button>

                                <button
                                    onClick={() =>
                                        deleteStudent(item.studentId)
                                    }
                                    style={{ marginLeft: "5px" }}
                                >
                                    Delete
                                </button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}

export default StudentCrud;
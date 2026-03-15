import { useState } from "react";
import axios from "axios";

function ResumeAnalyzer() {

  const [file, setFile] = useState(null);
  const [jobDescription, setJobDescription] = useState("");
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(false);

  const analyzeResume = async () => {

    if (!file || !jobDescription) {
      alert("Upload resume and enter job description");
      return;
    }

    try {

      // Upload Resume
      const formData = new FormData();
      formData.append("file", file);
      setLoading(true);
      {loading && <p>Analyzing resume...</p>}
      const uploadResponse = await axios.post(
        "https://localhost:7099/api/Resume/upload",
        formData
      );

      const resumeId = uploadResponse.data.id;
      console.log("Resume uploaded with ID:", resumeId);
      // Send for analysis
      const analysisResponse = await axios.post(
        "https://localhost:7099/api/Resume/full-analysis",
        {
          resumeId: resumeId,
          jobDescription: jobDescription
        }
      );
      setLoading(false);
      setResult(analysisResponse.data);

    } catch (error) {
      console.error(error);
      alert("Error analyzing resume");
    }

  };

  return (
  <div style={{maxWidth:"700px", margin:"auto"}}>

    {/* <h1 style={{textAlign:"center"}}>AI Resume Analyzer</h1> */}

    <div style={{
      border:"1px solid #ddd",
      padding:"20px",
      borderRadius:"10px",
      marginTop:"20px",
      background:"#f9f9f9"
    }}>

      <h3>Upload Resume</h3>

      <input
        type="file"
        onChange={(e)=>setFile(e.target.files[0])}
      />

      <h3 style={{marginTop:"20px"}}>Job Description</h3>

      <textarea
        rows="6"
        style={{width:"100%", padding:"10px"}}
        placeholder="Paste job description"
        onChange={(e)=>setJobDescription(e.target.value)}
      />

      <button
        onClick={analyzeResume}
        style={{
          marginTop:"20px",
          padding:"10px 20px",
          background:"#4CAF50",
          color:"white",
          border:"none",
          borderRadius:"5px",
          cursor:"pointer"
        }}
      >
        Analyze Resume
      </button>

    </div>

    {result && (
      <div style={{
        marginTop:"30px",
        border:"1px solid #ddd",
        padding:"20px",
        borderRadius:"10px"
      }}>

        <h2>Analysis Result</h2>

        <div style={{marginBottom:"20px"}}>

        <h3>ATS Score: {result.atsScore}%</h3>

          <div style={{
          width:"100%",
          height:"20px",
           background:
            result.atsScore > 75 ? "green" :
            result.atsScore > 50 ? "orange" :
            "red",
          borderRadius:"10px",
          overflow:"hidden"
        }}>

    <div style={{
      width:`${result.atsScore}%`,
      height:"100%",
      background:"#4CAF50"
    }}>
    </div>

  </div>

    </div>

        <div style={{display:"flex", gap:"40px"}}>

          <div>
  <h4>Matched Skills</h4>
  <div>
    {result.matchedSkills?.map((skill,index)=>(
      <span
        key={index}
        style={{
          display:"inline-block",
          background:"#4CAF50",
          color:"white",
          padding:"6px 12px",
          borderRadius:"20px",
          margin:"5px",
          fontSize:"14px"
        }}
      >
        {skill}
      </span>
    ))}
  </div>
</div>

<div>
  <h4>Missing Skills</h4>
  <div>
    {result.missingSkills?.map((skill,index)=>(
      <span
        key={index}
        style={{
          display:"inline-block",
          background:"#f44336",
          color:"white",
          padding:"6px 12px",
          borderRadius:"20px",
          margin:"5px",
          fontSize:"14px"
        }}
      >
        {skill}
      </span>
    ))}
  </div>
</div>

        </div>

      </div>
    )}

  </div>
);
}

export default ResumeAnalyzer;
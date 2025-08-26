// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMotionPacket : IMessage<GCMotionPacket>
    {
        private static readonly MessageParser<GCMotionPacket> _parser = new MessageParser<GCMotionPacket>(() => new GCMotionPacket());
        
        public static MessageParser<GCMotionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMotionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint victim_vid_;
        public uint VictimVid
        {
            get { return victim_vid_; }
            set { victim_vid_ = value; }
        }

        private uint motion_;
        public uint Motion
        {
            get { return motion_; }
            set { motion_ = value; }
        }

        public GCMotionPacket Clone() { return new GCMotionPacket(this); }

        public GCMotionPacket(GCMotionPacket other) : this()
        {
            vid_ = other.vid_;
            victim_vid_ = other.victim_vid_;
            motion_ = other.motion_;
        }

        public override bool Equals(object other) { return Equals(other as GCMotionPacket); }
        
        public bool Equals(GCMotionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMotionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}

// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCDigMotionPacket : IMessage<GCDigMotionPacket>
    {
        private static readonly MessageParser<GCDigMotionPacket> _parser = new MessageParser<GCDigMotionPacket>(() => new GCDigMotionPacket());
        
        public static MessageParser<GCDigMotionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCDigMotionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint target_vid_;
        public uint TargetVid
        {
            get { return target_vid_; }
            set { target_vid_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public GCDigMotionPacket Clone() { return new GCDigMotionPacket(this); }

        public GCDigMotionPacket(GCDigMotionPacket other) : this()
        {
            vid_ = other.vid_;
            target_vid_ = other.target_vid_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as GCDigMotionPacket); }
        
        public bool Equals(GCDigMotionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCDigMotionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}

// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCWalkModePacket : IMessage<GCWalkModePacket>
    {
        private static readonly MessageParser<GCWalkModePacket> _parser = new MessageParser<GCWalkModePacket>(() => new GCWalkModePacket());
        
        public static MessageParser<GCWalkModePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCWalkModePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint mode_;
        public uint Mode
        {
            get { return mode_; }
            set { mode_ = value; }
        }

        public GCWalkModePacket Clone() { return new GCWalkModePacket(this); }

        public GCWalkModePacket(GCWalkModePacket other) : this()
        {
            vid_ = other.vid_;
            mode_ = other.mode_;
        }

        public override bool Equals(object other) { return Equals(other as GCWalkModePacket); }
        
        public bool Equals(GCWalkModePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCWalkModePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}

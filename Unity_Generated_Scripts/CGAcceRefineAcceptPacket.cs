// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGAcceRefineAcceptPacket : IMessage<CGAcceRefineAcceptPacket>
    {
        private static readonly MessageParser<CGAcceRefineAcceptPacket> _parser = new MessageParser<CGAcceRefineAcceptPacket>(() => new CGAcceRefineAcceptPacket());
        
        public static MessageParser<CGAcceRefineAcceptPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGAcceRefineAcceptPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint window_type_;
        public uint WindowType
        {
            get { return window_type_; }
            set { window_type_ = value; }
        }

        public CGAcceRefineAcceptPacket Clone() { return new CGAcceRefineAcceptPacket(this); }

        public CGAcceRefineAcceptPacket(CGAcceRefineAcceptPacket other) : this()
        {
            window_type_ = other.window_type_;
        }

        public override bool Equals(object other) { return Equals(other as CGAcceRefineAcceptPacket); }
        
        public bool Equals(CGAcceRefineAcceptPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGAcceRefineAcceptPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}

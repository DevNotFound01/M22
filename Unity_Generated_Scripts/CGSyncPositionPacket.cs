// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGSyncPositionPacket : IMessage<CGSyncPositionPacket>
    {
        private static readonly MessageParser<CGSyncPositionPacket> _parser = new MessageParser<CGSyncPositionPacket>(() => new CGSyncPositionPacket());
        
        public static MessageParser<CGSyncPositionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGSyncPositionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<SyncPositionElement> elements_ = new Google.Protobuf.Collections.RepeatedField<SyncPositionElement>();
        public Google.Protobuf.Collections.RepeatedField<SyncPositionElement> Elements { get { return elements_; } }

        public CGSyncPositionPacket Clone() { return new CGSyncPositionPacket(this); }

        public CGSyncPositionPacket(CGSyncPositionPacket other) : this()
        {
            elements_.Add(other.elements_);
        }

        public override bool Equals(object other) { return Equals(other as CGSyncPositionPacket); }
        
        public bool Equals(CGSyncPositionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGSyncPositionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}

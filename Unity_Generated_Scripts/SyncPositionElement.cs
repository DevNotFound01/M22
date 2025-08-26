// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class SyncPositionElement : IMessage<SyncPositionElement>
    {
        private static readonly MessageParser<SyncPositionElement> _parser = new MessageParser<SyncPositionElement>(() => new SyncPositionElement());
        
        public static MessageParser<SyncPositionElement> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public SyncPositionElement() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint x_;
        public uint X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private uint y_;
        public uint Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        public SyncPositionElement Clone() { return new SyncPositionElement(this); }

        public SyncPositionElement(SyncPositionElement other) : this()
        {
            vid_ = other.vid_;
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as SyncPositionElement); }
        
        public bool Equals(SyncPositionElement other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(SyncPositionElement other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}

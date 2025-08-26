// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TItemPos : IMessage<TItemPos>
    {
        private static readonly MessageParser<TItemPos> _parser = new MessageParser<TItemPos>(() => new TItemPos());
        
        public static MessageParser<TItemPos> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TItemPos() { OnConstruction(); }

        partial void OnConstruction();

        private uint window_type_;
        public uint WindowType
        {
            get { return window_type_; }
            set { window_type_ = value; }
        }

        private uint cell_;
        public uint Cell
        {
            get { return cell_; }
            set { cell_ = value; }
        }

        public TItemPos Clone() { return new TItemPos(this); }

        public TItemPos(TItemPos other) : this()
        {
            window_type_ = other.window_type_;
            cell_ = other.cell_;
        }

        public override bool Equals(object other) { return Equals(other as TItemPos); }
        
        public bool Equals(TItemPos other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TItemPos other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
